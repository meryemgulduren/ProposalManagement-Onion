using SO.Domain.Entities.Common;
using SO.Domain.Entities.ProposalModule;
using System;
using System.Collections.Generic;

namespace SO.Domain.Entities.AccountModule
{
    public class ContactPerson : BaseEntity
    {
        public Guid AccountId { get; set; }
        public Guid? AddressId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Title { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual Account Account { get; set; } = null!;
        public virtual Address? Address { get; set; }
        public virtual ICollection<Proposal> Proposals { get; set; } = new List<Proposal>();
    }
}
//testttt
