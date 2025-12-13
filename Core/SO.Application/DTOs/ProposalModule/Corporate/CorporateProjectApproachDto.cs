using System;
using System.Collections.Generic;

namespace SO.Application.DTOs.ProposalModule.Corporate
{
    public class CorporateProjectApproachDto
    {
        public string ProposalId { get; set; } = string.Empty;
        public string? Phasing { get; set; }
        public string? OutsourcingPlans { get; set; }
        public string? Interoperability { get; set; }
        public List<ProjectTimeframeItem> Timeframes { get; set; } = new();
    }

    public class ProjectTimeframeItem
    {
        public string Activity { get; set; } = string.Empty;
        public DateTime? Date { get; set; }
        public string? Rationale { get; set; }
    }
}


