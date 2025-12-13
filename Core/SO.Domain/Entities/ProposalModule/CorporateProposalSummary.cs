using System;
using System.Collections.Generic;
using SO.Domain.Entities.Common;

namespace SO.Domain.Entities.ProposalModule
{
    public class CorporateProposalSummary : BaseEntity
    {
        public Guid ProposalId { get; set; }

        public string? ProjectDescription { get; set; }

        public string? StatementOfNeedOrOpportunity { get; set; }

        public virtual Proposal Proposal { get; set; } = null!;

        public virtual ICollection<CorporateBusinessObjective> BusinessObjectives { get; set; } = new List<CorporateBusinessObjective>();
    }
}


