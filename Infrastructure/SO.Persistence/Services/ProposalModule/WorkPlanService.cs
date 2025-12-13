using Microsoft.EntityFrameworkCore;
using SO.Application.Abstractions.Services.ProposalModule;
using SO.Application.Constants;
using SO.Application.DTOs.ProposalModule.WorkPlan;
using SO.Domain.Entities.ProposalModule;
using SO.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SO.Persistence.Services.ProposalModule
{
    public class WorkPlanService : IWorkPlanService
    {
        private readonly SODbContext _context;

        public WorkPlanService(SODbContext context)
        {
            _context = context;
        }

        public async Task<List<WorkPlanNodeDto>> GetWorkPlanTreeAsync(Guid proposalId)
        {
            await EnsureDefaultRootsAsync(proposalId);

            var items = await _context.WorkPlanItems
                .Where(wp => wp.ProposalId == proposalId && !wp.IsDeleted)
                .OrderBy(wp => wp.DisplayOrder)
                .ThenBy(wp => wp.Code)
                .ToListAsync();

            var lookup = items.ToDictionary(
                item => item.Id,
                item => new WorkPlanNodeDto
                {
                    Id = item.Id,
                    ProposalId = item.ProposalId,
                    ParentId = item.ParentId,
                    Code = item.Code,
                    Description = item.Description,
                    Resources = item.Resources,
                    SystemKey = item.SystemKey,
                    IsSystemRoot = item.IsSystemRoot,
                    ResponsiblePersonKey = item.ResponsibleKey,
                    ResponsiblePersonName = item.ResponsibleName,
                    ResponsibleUnitRate = item.UnitRate,
                    WorkingHours = item.WorkingHours,
                    OvertimeHours = item.OvertimeHours,
                    WeekendHours = item.WeekendHours,
                    PerDiem = item.PerDiem,
                    TotalAmount = item.TotalAmount,
                    StartMonth = item.StartMonth,
                    DurationMonths = item.DurationMonths,
                    DisplayOrder = item.DisplayOrder,
                    Children = new List<WorkPlanNodeDto>()
                });

            var roots = new List<WorkPlanNodeDto>();

            foreach (var node in lookup.Values.OrderBy(n => n.DisplayOrder))
            {
                if (node.ParentId.HasValue && lookup.TryGetValue(node.ParentId.Value, out var parent))
                {
                    parent.Children.Add(node);
                }
                else
                {
                    roots.Add(node);
                }
            }

            var orderedRoots = SortChildrenRecursively(roots).ToList();

            return orderedRoots;
        }

        public async Task SaveWorkPlanTreeAsync(Guid proposalId, IEnumerable<WorkPlanNodeDto> nodes)
        {
            var nodeList = nodes?.ToList() ?? new List<WorkPlanNodeDto>();
            RecalculateFinancials(nodeList);

            var existingItems = await _context.WorkPlanItems
                .Where(wp => wp.ProposalId == proposalId)
                .ToListAsync();

            var existingLookup = existingItems.ToDictionary(wp => wp.Id);
            var persistedIds = new HashSet<Guid>();

            PersistLevel(nodeList, proposalId, null, string.Empty, existingLookup, persistedIds);

            foreach (var entity in existingItems.Where(e => !persistedIds.Contains(e.Id)))
            {
                entity.IsDeleted = true;
                entity.ModifiedDate = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
        }

        private void PersistLevel(
            IList<WorkPlanNodeDto> nodes,
            Guid proposalId,
            Guid? parentId,
            string prefix,
            IDictionary<Guid, WorkPlanItem> existingLookup,
            ISet<Guid> persistedIds)
        {
            if (nodes == null || nodes.Count == 0)
            {
                return;
            }

            for (int index = 0; index < nodes.Count; index++)
            {
                var node = nodes[index];
                var code = string.IsNullOrWhiteSpace(prefix) ? $"{index + 1}" : $"{prefix}.{index + 1}";

                WorkPlanItem entity;

                if (node.IsSystemRoot && string.IsNullOrWhiteSpace(node.SystemKey))
                {
                    node.SystemKey = WorkPlanDefaults.RootDefinitions
                        .FirstOrDefault(r => r.Title.Equals(node.Description ?? string.Empty, StringComparison.OrdinalIgnoreCase))
                        ?.Key;
                }

                if (node.Id.HasValue && existingLookup.TryGetValue(node.Id.Value, out entity))
                {
                    entity.Description = node.Description ?? string.Empty;
                    entity.Resources = node.Resources;
                }
                else
                {
                    entity = new WorkPlanItem
                    {
                        Id = Guid.NewGuid(),
                        ProposalId = proposalId,
                        ParentId = parentId,
                        Description = node.Description ?? string.Empty,
                        Resources = node.Resources,
                        DisplayOrder = index,
                        Code = code,
                        IsDeleted = false
                    };

                    _context.WorkPlanItems.Add(entity);
                    existingLookup[entity.Id] = entity;
                }

                entity.StartMonth = node.StartMonth;
                entity.DurationMonths = node.DurationMonths;
                entity.DisplayOrder = index;
                entity.ParentId = parentId;
                entity.Code = code;
                entity.ProposalId = proposalId;
                entity.IsDeleted = false;
                entity.ModifiedDate = DateTime.UtcNow;
                entity.WorkingHours = node.WorkingHours;
                entity.OvertimeHours = node.OvertimeHours;
                entity.WeekendHours = node.WeekendHours;
                entity.PerDiem = node.PerDiem;
                entity.UnitRate = node.ResponsibleUnitRate;
                entity.TotalAmount = node.TotalAmount;
                entity.ResponsibleKey = node.ResponsiblePersonKey;
                entity.ResponsibleName = node.ResponsiblePersonName;
                entity.SystemKey = node.SystemKey;
                entity.IsSystemRoot = node.IsSystemRoot;

                existingLookup[entity.Id] = entity;
                node.Id = entity.Id;
                node.Code = code;
                node.ParentId = parentId;
                node.DisplayOrder = index;

                persistedIds.Add(entity.Id);

                if (node.Children != null && node.Children.Count > 0)
                {
                    PersistLevel(node.Children, proposalId, entity.Id, code, existingLookup, persistedIds);
                }
            }
        }

        private async Task EnsureDefaultRootsAsync(Guid proposalId)
        {
            var roots = await _context.WorkPlanItems
                .Where(wp => wp.ProposalId == proposalId && wp.ParentId == null)
                .ToListAsync();

            var hasChanges = false;

            foreach (var (definition, order) in WorkPlanDefaults.RootDefinitions.Select((d, idx) => (d, idx)))
            {
                var existing = roots.FirstOrDefault(r =>
                    (!string.IsNullOrEmpty(r.SystemKey) && r.SystemKey == definition.Key) ||
                    (string.IsNullOrEmpty(r.SystemKey) &&
                     r.Description.Equals(definition.Title, StringComparison.OrdinalIgnoreCase)));

                if (existing == null)
                {
                    existing = new WorkPlanItem
                    {
                        Id = Guid.NewGuid(),
                        ProposalId = proposalId,
                        ParentId = null,
                        Description = definition.Title,
                        Code = (order + 1).ToString(),
                        DisplayOrder = order,
                        IsDeleted = false,
                        IsSystemRoot = true,
                        SystemKey = definition.Key
                    };
                    _context.WorkPlanItems.Add(existing);
                    hasChanges = true;
                }
                else
                {
                    if (existing.IsDeleted)
                    {
                        existing.IsDeleted = false;
                        hasChanges = true;
                    }

                    if (!existing.IsSystemRoot)
                    {
                        existing.IsSystemRoot = true;
                        hasChanges = true;
                    }

                    if (!string.Equals(existing.Description, definition.Title, StringComparison.Ordinal))
                    {
                        existing.Description = definition.Title;
                        hasChanges = true;
                    }

                    if (existing.SystemKey != definition.Key)
                    {
                        existing.SystemKey = definition.Key;
                        hasChanges = true;
                    }

                    if (existing.DisplayOrder != order)
                    {
                        existing.DisplayOrder = order;
                        hasChanges = true;
                    }
                }
            }

            if (hasChanges)
            {
                await _context.SaveChangesAsync();
            }
        }

        private void RecalculateFinancials(IList<WorkPlanNodeDto> nodes)
        {
            if (nodes == null || nodes.Count == 0)
            {
                return;
            }

            foreach (var node in nodes)
            {
                if (node.Children != null && node.Children.Count > 0)
                {
                    RecalculateFinancials(node.Children);

                    node.WorkingHours = node.Children.Sum(c => c.WorkingHours ?? 0m);
                    node.OvertimeHours = node.Children.Sum(c => c.OvertimeHours ?? 0m);
                    node.WeekendHours = node.Children.Sum(c => c.WeekendHours ?? 0m);
                    node.PerDiem = node.Children.Sum(c => c.PerDiem ?? 0m);
                    node.TotalAmount = node.Children.Sum(c => c.TotalAmount ?? 0m);
                    node.ResponsiblePersonKey = null;
                    node.ResponsiblePersonName = null;
                    node.ResponsibleUnitRate = null;
                }
                else
                {
                    var workingHours = NormalizeDecimal(node.WorkingHours);
                    var overtimeHours = NormalizeDecimal(node.OvertimeHours);
                    var weekendHours = NormalizeDecimal(node.WeekendHours);
                    var perDiem = NormalizeDecimal(node.PerDiem);
                    var unitRate = NormalizeDecimal(node.ResponsibleUnitRate);

                    var laborHours = workingHours + overtimeHours + weekendHours;
                    var laborCost = laborHours * unitRate;

                    node.WorkingHours = workingHours;
                    node.OvertimeHours = overtimeHours;
                    node.WeekendHours = weekendHours;
                    node.PerDiem = perDiem;
                    node.ResponsibleUnitRate = unitRate;
                    node.TotalAmount = laborCost + perDiem;
                }
            }
        }

        private decimal NormalizeDecimal(decimal? value) => value ?? 0m;

        private IList<WorkPlanNodeDto> SortChildrenRecursively(IList<WorkPlanNodeDto> nodes)
        {
            if (nodes == null || nodes.Count == 0)
            {
                return new List<WorkPlanNodeDto>();
            }

            var ordered = nodes
                .OrderBy(n => n.DisplayOrder)
                .ThenBy(n => n.Code, StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var node in ordered)
            {
                if (node.Children != null && node.Children.Count > 0)
                {
                    node.Children = SortChildrenRecursively(node.Children)
                        .ToList();
                }
            }

            return ordered;
        }
    }
}
