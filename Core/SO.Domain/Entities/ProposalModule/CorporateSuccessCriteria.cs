using System;
using SO.Domain.Entities.Common;

namespace SO.Domain.Entities.ProposalModule
{
    public class CorporateSuccessCriteria : BaseEntity
    {
        public Guid ProposalId { get; set; }
        public string? Criteria { get; set; }
    }
}


