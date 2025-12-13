using System;
using SO.Domain.Entities.Common;

namespace SO.Domain.Entities.ProposalModule
{
    public class CorporateInitiatorSponsor : BaseEntity
    {
        public Guid ProposalId { get; set; }

        public string Role { get; set; } = string.Empty; // Project Initiator / Project Sponsor

        public string Name { get; set; } = string.Empty; // Person or role name

        public string? Responsibilities { get; set; }
    }
}


