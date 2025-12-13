using System;
using SO.Domain.Entities.Common;

namespace SO.Domain.Entities.ProposalModule
{
    public class CorporateCustomerBeneficiary : BaseEntity
    {
        public Guid ProposalId { get; set; }
        public string CustomerOrBeneficiary { get; set; } = string.Empty;
        public string? NeedsAndConcern { get; set; }
    }
}


