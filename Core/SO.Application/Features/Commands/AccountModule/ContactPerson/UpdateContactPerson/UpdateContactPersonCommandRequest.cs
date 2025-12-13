using MediatR;
using System;

namespace SO.Application.Features.Commands.AccountModule.ContactPerson.UpdateContactPerson
{
    public class UpdateContactPersonCommandRequest : IRequest<UpdateContactPersonCommandResponse>
    {
        public string Id { get; set; } = string.Empty;
        public Guid AccountId { get; set; }
        public Guid AddressId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Title { get; set; }
        public bool IsActive { get; set; } = true;
    }
}

