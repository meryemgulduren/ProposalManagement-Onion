using System;
using SO.Domain.Entities.Common;

namespace SO.Domain.Entities.ProposalModule
{
    public class CorporateResourceRequirement : BaseEntity
    {
        public Guid ProposalId { get; set; }
        public string Resource { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}


