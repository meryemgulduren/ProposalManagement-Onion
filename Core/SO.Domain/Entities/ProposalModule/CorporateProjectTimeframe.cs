using System;
using SO.Domain.Entities.Common;

namespace SO.Domain.Entities.ProposalModule
{
    public class CorporateProjectTimeframe : BaseEntity
    {
        public Guid ProposalId { get; set; }
        public string Activity { get; set; } = string.Empty;
        public DateTime? Date { get; set; }
        public string? Rationale { get; set; }
    }
}


