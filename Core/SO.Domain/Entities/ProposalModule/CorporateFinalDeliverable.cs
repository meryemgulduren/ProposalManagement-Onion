using System;
using SO.Domain.Entities.Common;

namespace SO.Domain.Entities.ProposalModule
{
    public class CorporateFinalDeliverable : BaseEntity
    {
        public Guid ProposalId { get; set; }
        public string Deliverable { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime? PlannedCompletionDate { get; set; }
    }
}


