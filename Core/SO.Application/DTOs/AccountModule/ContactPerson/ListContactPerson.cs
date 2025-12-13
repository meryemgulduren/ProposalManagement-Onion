using System;

namespace SO.Application.DTOs.AccountModule.ContactPerson
{
    public class ListContactPerson
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
        public string AccountName { get; set; } = string.Empty;
        public Guid? AddressId { get; set; }
        public string AddressName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Title { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? CreatedById { get; set; }
        public string? CreatedBy { get; set; }
    }
}

