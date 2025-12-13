using System;
using System.Collections.Generic;

namespace SO.Application.DTOs.ProposalModule.WorkPlan
{
    public class WorkPlanNodeDto
    {
        public Guid? Id { get; set; }
        public Guid ProposalId { get; set; }
        public Guid? ParentId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Resources { get; set; }
        public string? SystemKey { get; set; }
        public bool IsSystemRoot { get; set; }
        public string? ResponsiblePersonKey { get; set; }
        public string? ResponsiblePersonName { get; set; }
        public decimal? ResponsibleUnitRate { get; set; }
        public decimal? WorkingHours { get; set; }
        public decimal? OvertimeHours { get; set; }
        public decimal? WeekendHours { get; set; }
        public decimal? PerDiem { get; set; }
        public decimal? TotalAmount { get; set; }
        public int? StartMonth { get; set; }
        public int? DurationMonths { get; set; }
        public int DisplayOrder { get; set; }
        public List<WorkPlanNodeDto> Children { get; set; } = new List<WorkPlanNodeDto>();
    }
}
