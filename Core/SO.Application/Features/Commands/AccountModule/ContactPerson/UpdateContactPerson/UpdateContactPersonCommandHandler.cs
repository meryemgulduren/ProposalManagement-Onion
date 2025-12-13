using MediatR;
using SO.Application.Abstractions.Services.AccountModule;
using SO.Application.DTOs.AccountModule.ContactPerson;
using System.Threading;
using System.Threading.Tasks;

namespace SO.Application.Features.Commands.AccountModule.ContactPerson.UpdateContactPerson
{
    public class UpdateContactPersonCommandHandler : IRequestHandler<UpdateContactPersonCommandRequest, UpdateContactPersonCommandResponse>
    {
        private readonly IContactPersonService _contactPersonService;

        public UpdateContactPersonCommandHandler(IContactPersonService contactPersonService)
        {
            _contactPersonService = contactPersonService;
        }

        public async Task<UpdateContactPersonCommandResponse> Handle(UpdateContactPersonCommandRequest request, CancellationToken cancellationToken)
        {
            await _contactPersonService.UpdateContactPersonAsync(new SO.Application.DTOs.AccountModule.ContactPerson.UpdateContactPerson
            {
                Id = request.Id,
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

