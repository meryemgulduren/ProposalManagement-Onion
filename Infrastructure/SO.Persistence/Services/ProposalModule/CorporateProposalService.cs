using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SO.Application.Abstractions.Services.ProposalModule;
using SO.Application.DTOs.ProposalModule.Corporate;
using SO.Persistence.Contexts;
using SO.Domain.Entities.ProposalModule;

namespace SO.Persistence.Services.ProposalModule
{
    public class CorporateProposalService : ICorporateProposalService
    {
        private readonly SODbContext _context;

        public CorporateProposalService(SODbContext context)
        {
            _context = context;
        }

        public async Task<string> UpsertProjectSummaryAsync(CorporateProposalSummaryDto dto)
        {
            if (!Guid.TryParse(dto.ProposalId, out var proposalId))
                throw new ArgumentException("Invalid proposal id");

            var summary = await _context.Set<CorporateProposalSummary>()
                .Include(s => s.BusinessObjectives)
                .FirstOrDefaultAsync(s => s.ProposalId == proposalId);

            if (summary == null)
            {
                summary = new CorporateProposalSummary
                {
                    ProposalId = proposalId,
                    ProjectDescription = dto.ProjectDescription,
                    StatementOfNeedOrOpportunity = dto.StatementOfNeedOrOpportunity
                };
                _context.Add(summary);
            }
            else
            {
                summary.ProjectDescription = dto.ProjectDescription;
                summary.StatementOfNeedOrOpportunity = dto.StatementOfNeedOrOpportunity;
                // replace objectives
                _context.RemoveRange(summary.BusinessObjectives);
            }

            if (dto.BusinessObjectives != null && dto.BusinessObjectives.Any())
            {
                foreach (var bo in dto.BusinessObjectives)
                {
                    summary.BusinessObjectives.Add(new CorporateBusinessObjective
                    {
                        Objective = bo.Objective ?? string.Empty,
                        AlignmentWithStrategicInitiatives = bo.Alignment ?? string.Empty
                    });
                }
            }

            await _context.SaveChangesAsync();
            return summary.Id.ToString();
        }

        public async Task<CorporateProposalSummaryDto?> GetProjectSummaryAsync(string proposalId)
        {
            if (!Guid.TryParse(proposalId, out var id))
                return null;

            var summary = await _context.Set<CorporateProposalSummary>()
                .Include(s => s.BusinessObjectives)
                .FirstOrDefaultAsync(s => s.ProposalId == id);

            if (summary == null) return null;

            return new CorporateProposalSummaryDto
            {
                ProposalId = proposalId,
                ProjectDescription = summary.ProjectDescription,
                StatementOfNeedOrOpportunity = summary.StatementOfNeedOrOpportunity,
                BusinessObjectives = summary.BusinessObjectives
                    .Select(o => new CorporateBusinessObjectiveDto
                    {
                        Objective = o.Objective,
                        Alignment = o.AlignmentWithStrategicInitiatives
                    }).ToList()
            };
        }

        public async Task UpsertInitiatorSponsorAsync(CorporateInitiatorSponsorDto dto)
        {
            if (!Guid.TryParse(dto.ProposalId, out var proposalId))
                throw new ArgumentException("Invalid proposal id");

            // Remove existing initiator/sponsor rows
            var existing = await _context.Set<CorporateInitiatorSponsor>()
                .Where(x => x.ProposalId == proposalId)
                .ToListAsync();
            if (existing.Any())
            {
                _context.RemoveRange(existing);
            }

            // Insert new rows (Initiator and Sponsor)
            if (dto.Initiator != null)
            {
                _context.Add(new CorporateInitiatorSponsor
                {
                    ProposalId = proposalId,
                    Role = string.IsNullOrWhiteSpace(dto.Initiator.Role) ? "Project Initiator" : dto.Initiator.Role,
                    Name = dto.Initiator.Name ?? string.Empty,
                    Responsibilities = dto.Initiator.Responsibilities
                });
            }
            if (dto.Sponsor != null)
            {
                _context.Add(new CorporateInitiatorSponsor
                {
                    ProposalId = proposalId,
                    Role = string.IsNullOrWhiteSpace(dto.Sponsor.Role) ? "Project Sponsor" : dto.Sponsor.Role,
                    Name = dto.Sponsor.Name ?? string.Empty,
                    Responsibilities = dto.Sponsor.Responsibilities
                });
            }

            await _context.SaveChangesAsync();
        }

        public async Task<CorporateInitiatorSponsorDto?> GetInitiatorSponsorAsync(string proposalId)
        {
            if (!Guid.TryParse(proposalId, out var id))
                return null;

            var rows = await _context.Set<CorporateInitiatorSponsor>()
                .Where(x => x.ProposalId == id)
                .ToListAsync();

            if (!rows.Any()) return new CorporateInitiatorSponsorDto { ProposalId = proposalId };

            var dto = new CorporateInitiatorSponsorDto
            {
                ProposalId = proposalId,
                Initiator = new InitiatorSponsorItem(),
                Sponsor = new InitiatorSponsorItem()
            };

            foreach (var r in rows)
            {
                var role = r.Role ?? string.Empty;
                // Check for "Başlatıcı" (Turkish) or "Initiator" (English)
                var isInitiator = role.IndexOf("Başlatıcı", System.StringComparison.OrdinalIgnoreCase) >= 0 
                                   || role.IndexOf("initiator", System.StringComparison.OrdinalIgnoreCase) >= 0
                                   || role.IndexOf("Başlat", System.StringComparison.OrdinalIgnoreCase) >= 0;
                if (isInitiator)
                {
                    dto.Initiator = new InitiatorSponsorItem { Role = r.Role, Name = r.Name, Responsibilities = r.Responsibilities };
                }
                else if (!string.IsNullOrWhiteSpace(r.Name)) // Only assign sponsor if name is not empty
                {
                    dto.Sponsor = new InitiatorSponsorItem { Role = r.Role, Name = r.Name, Responsibilities = r.Responsibilities };
                }
            }

            return dto;
        }

        public async Task UpsertCustomersAndDeliverablesAsync(CorporateCustomersDeliverablesDto dto)
        {
            if (!Guid.TryParse(dto.ProposalId, out var proposalId))
                throw new ArgumentException("Invalid proposal id");

            // Replace existing rows
            var existingCustomers = await _context.Set<CorporateCustomerBeneficiary>()
                .Where(x => x.ProposalId == proposalId).ToListAsync();
            if (existingCustomers.Any()) _context.RemoveRange(existingCustomers);

            var existingDeliverables = await _context.Set<CorporateFinalDeliverable>()
                .Where(x => x.ProposalId == proposalId).ToListAsync();
            if (existingDeliverables.Any()) _context.RemoveRange(existingDeliverables);

            if (dto.Customers != null)
            {
                foreach (var c in dto.Customers)
                {
                    _context.Add(new CorporateCustomerBeneficiary
                    {
                        ProposalId = proposalId,
                        CustomerOrBeneficiary = c.CustomerOrBeneficiary ?? string.Empty,
                        NeedsAndConcern = c.NeedsAndConcern
                    });
                }
            }

            if (dto.FinalDeliverables != null)
            {
                foreach (var d in dto.FinalDeliverables)
                {
                    _context.Add(new CorporateFinalDeliverable
                    {
                        ProposalId = proposalId,
                        Deliverable = d.Deliverable ?? string.Empty,
                        Description = d.Description,
                        PlannedCompletionDate = d.PlannedCompletionDate
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task<CorporateCustomersDeliverablesDto?> GetCustomersAndDeliverablesAsync(string proposalId)
        {
            if (!Guid.TryParse(proposalId, out var id)) return null;

            var customers = await _context.Set<CorporateCustomerBeneficiary>().Where(x => x.ProposalId == id).ToListAsync();
            var deliverables = await _context.Set<CorporateFinalDeliverable>().Where(x => x.ProposalId == id).ToListAsync();

            return new CorporateCustomersDeliverablesDto
            {
                ProposalId = proposalId,
                Customers = customers.Select(x => new CustomerBeneficiaryItem { CustomerOrBeneficiary = x.CustomerOrBeneficiary, NeedsAndConcern = x.NeedsAndConcern }).ToList(),
                FinalDeliverables = deliverables.Select(x => new FinalDeliverableItem { Deliverable = x.Deliverable, Description = x.Description, PlannedCompletionDate = x.PlannedCompletionDate }).ToList()
            };
        }

        public async Task UpsertProjectApproachAsync(CorporateProjectApproachDto dto)
        {
            if (!Guid.TryParse(dto.ProposalId, out var proposalId))
                throw new ArgumentException("Invalid proposal id");

            var approach = await _context.Set<CorporateProjectApproach>()
                .FirstOrDefaultAsync(x => x.ProposalId == proposalId);

            if (approach == null)
            {
                approach = new CorporateProjectApproach
                {
                    ProposalId = proposalId,
                    Phasing = dto.Phasing,
                    OutsourcingPlans = dto.OutsourcingPlans,
                    Interoperability = dto.Interoperability
                };
                _context.Add(approach);
            }
            else
            {
                approach.Phasing = dto.Phasing;
                approach.OutsourcingPlans = dto.OutsourcingPlans;
                approach.Interoperability = dto.Interoperability;
            }

            var existingTimes = await _context.Set<CorporateProjectTimeframe>()
                .Where(x => x.ProposalId == proposalId).ToListAsync();
            if (existingTimes.Any()) _context.RemoveRange(existingTimes);

            if (dto.Timeframes != null)
            {
                foreach (var t in dto.Timeframes)
                {
                    _context.Add(new CorporateProjectTimeframe
                    {
                        ProposalId = proposalId,
                        Activity = t.Activity ?? string.Empty,
                        Date = t.Date,
                        Rationale = t.Rationale
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task<CorporateProjectApproachDto?> GetProjectApproachAsync(string proposalId)
        {
            if (!Guid.TryParse(proposalId, out var id)) return null;
            var approach = await _context.Set<CorporateProjectApproach>().FirstOrDefaultAsync(x => x.ProposalId == id);
            var times = await _context.Set<CorporateProjectTimeframe>().Where(x => x.ProposalId == id).ToListAsync();
            return new CorporateProjectApproachDto
            {
                ProposalId = proposalId,
                Phasing = approach?.Phasing,
                OutsourcingPlans = approach?.OutsourcingPlans,
                Interoperability = approach?.Interoperability,
                Timeframes = times.Select(x => new ProjectTimeframeItem { Activity = x.Activity, Date = x.Date, Rationale = x.Rationale }).ToList()
            };
        }

        public async Task UpsertResourceRequirementsAsync(CorporateResourceRequirementsDto dto)
        {
            if (!Guid.TryParse(dto.ProposalId, out var proposalId)) throw new ArgumentException("Invalid proposal id");

            var existing = await _context.Set<CorporateResourceRequirement>()
                .Where(x => x.ProposalId == proposalId).ToListAsync();
            if (existing.Any()) _context.RemoveRange(existing);

            if (dto.Requirements != null)
            {
                foreach (var r in dto.Requirements)
                {
                    _context.Add(new CorporateResourceRequirement
                    {
                        ProposalId = proposalId,
                        Resource = r.Resource ?? string.Empty,
                        Description = r.Description
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task<CorporateResourceRequirementsDto?> GetResourceRequirementsAsync(string proposalId)
        {
            if (!Guid.TryParse(proposalId, out var id)) return null;
            var rows = await _context.Set<CorporateResourceRequirement>()
                .Where(x => x.ProposalId == id).ToListAsync();
            return new CorporateResourceRequirementsDto
            {
                ProposalId = proposalId,
                Requirements = rows.Select(x => new ResourceRequirementItem { Resource = x.Resource, Description = x.Description }).ToList()
            };
        }

        public async Task UpsertSuccessCriteriaAsync(CorporateSuccessCriteriaDto dto)
        {
            if (!Guid.TryParse(dto.ProposalId, out var proposalId)) throw new ArgumentException("Invalid proposal id");
            var row = await _context.Set<CorporateSuccessCriteria>().FirstOrDefaultAsync(x => x.ProposalId == proposalId);
            if (row == null)
            {
                row = new CorporateSuccessCriteria { ProposalId = proposalId, Criteria = dto.Criteria };
                _context.Add(row);
            }
            else
            {
                row.Criteria = dto.Criteria;
            }
            await _context.SaveChangesAsync();
        }

        public async Task<CorporateSuccessCriteriaDto?> GetSuccessCriteriaAsync(string proposalId)
        {
            if (!Guid.TryParse(proposalId, out var id)) return null;
            var row = await _context.Set<CorporateSuccessCriteria>().FirstOrDefaultAsync(x => x.ProposalId == id);
            return new CorporateSuccessCriteriaDto { ProposalId = proposalId, Criteria = row?.Criteria };
        }

        public async Task UpsertCriticalSuccessFactorsAsync(CorporateCriticalSuccessFactorsDto dto)
        {
            if (!Guid.TryParse(dto.ProposalId, out var proposalId)) throw new ArgumentException("Invalid proposal id");
            var existing = await _context.Set<CorporateCriticalSuccessFactor>()
                .Where(x => x.ProposalId == proposalId).ToListAsync();
            if (existing.Any()) _context.RemoveRange(existing);

            if (dto.Factors != null)
            {
                foreach (var f in dto.Factors)
                {
                    _context.Add(new CorporateCriticalSuccessFactor
                    {
                        ProposalId = proposalId,
                        Factor = f.Factor ?? string.Empty,
                        Description = f.Description
                    });
                }
            }
            await _context.SaveChangesAsync();
        }

        public async Task<CorporateCriticalSuccessFactorsDto?> GetCriticalSuccessFactorsAsync(string proposalId)
        {
            if (!Guid.TryParse(proposalId, out var id)) return null;
            var rows = await _context.Set<CorporateCriticalSuccessFactor>()
                .Where(x => x.ProposalId == id).ToListAsync();
            return new CorporateCriticalSuccessFactorsDto
            {
                ProposalId = proposalId,
                Factors = rows.Select(x => new CriticalSuccessFactorItem { Factor = x.Factor, Description = x.Description }).ToList()
            };
        }
    }
}


