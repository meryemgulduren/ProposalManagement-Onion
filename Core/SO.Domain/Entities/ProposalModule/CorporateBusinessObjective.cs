using System;
using SO.Domain.Entities.Common;

namespace SO.Domain.Entities.ProposalModule
{
    public class CorporateBusinessObjective : BaseEntity
    {
        public Guid CorporateProposalSummaryId { get; set; }
        public string Objective { get; set; } = string.Empty;
        public string AlignmentWithStrategicInitiatives { get; set; } = string.Empty;

        public virtual CorporateProposalSummary CorporateProposalSummary { get; set; } = null!;
    }
}


