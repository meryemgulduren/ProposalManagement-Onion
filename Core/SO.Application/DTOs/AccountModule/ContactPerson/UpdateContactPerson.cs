using System;

namespace SO.Application.DTOs.AccountModule.ContactPerson
{
    public class UpdateContactPerson
    {
        public string Id { get; set; } = string.Empty;
        public Guid AccountId { get; set; }
        public Guid AddressId { get; set; } // Required - artık nullable değil
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Title { get; set; }
        public bool IsActive { get; set; } = true;
    }
}

