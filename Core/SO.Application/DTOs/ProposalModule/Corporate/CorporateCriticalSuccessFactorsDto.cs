using System.Collections.Generic;

namespace SO.Application.DTOs.ProposalModule.Corporate
{
    public class CorporateCriticalSuccessFactorsDto
    {
        public string ProposalId { get; set; } = string.Empty;
        public List<CriticalSuccessFactorItem> Factors { get; set; } = new();
    }

    public class CriticalSuccessFactorItem
    {
        public string Factor { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}


