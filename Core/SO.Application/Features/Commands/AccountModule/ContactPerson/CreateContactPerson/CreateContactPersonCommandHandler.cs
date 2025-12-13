using MediatR;
using SO.Application.Abstractions.Services.AccountModule;
using SO.Application.DTOs.AccountModule.ContactPerson;
using System.Threading;
using System.Threading.Tasks;

namespace SO.Application.Features.Commands.AccountModule.ContactPerson.CreateContactPerson
{
    public class CreateContactPersonCommandHandler : IRequestHandler<CreateContactPersonCommandRequest, CreateContactPersonCommandResponse>
    {
        private readonly IContactPersonService _contactPersonService;

        public CreateContactPersonCommandHandler(IContactPersonService contactPersonService)
        {
            _contactPersonService = contactPersonService;
        }

        public async Task<CreateContactPersonCommandResponse> Handle(CreateContactPersonCommandRequest request, CancellationToken cancellationToken)
        {
            await _contactPersonService.CreateContactPersonAsync(new SO.Application.DTOs.AccountModule.ContactPerson.CreateContactPerson
            {
                AccountId = request.AccountId,
                AddressId = request.AddressId,
                Name = request.Name,
                Phone = request.Phone,
                Email = request.Email,
                Title = request.Title,
                IsActive = request.IsActive
            });
            return new();
        }
    }
}

