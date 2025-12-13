using System;

namespace SO.Application.DTOs.AccountModule.ContactPerson
{
    public class SingleContactPerson
    {
        public string Id { get; set; } = string.Empty;
        public Guid AccountId { get; set; }
        public string AccountName { get; set; } = string.Empty;
        public Guid? AddressId { get; set; }
        public string AddressName { get; set; } = string.Empty;
        public string AddressLine1 { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Title { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}

