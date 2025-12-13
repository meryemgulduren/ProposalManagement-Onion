using MediatR;
using SO.Application.Abstractions.Services.AccountModule;
using System.Threading;
using System.Threading.Tasks;

namespace SO.Application.Features.Commands.AccountModule.ContactPerson.DeleteContactPerson
{
    public class DeleteContactPersonCommandHandler : IRequestHandler<DeleteContactPersonCommandRequest, DeleteContactPersonCommandResponse>
    {
        private readonly IContactPersonService _contactPersonService;

        public DeleteContactPersonCommandHandler(IContactPersonService contactPersonService)
        {
            _contactPersonService = contactPersonService;
        }

        public async Task<DeleteContactPersonCommandResponse> Handle(DeleteContactPersonCommandRequest request, CancellationToken cancellationToken)
        {
            await _contactPersonService.DeleteContactPersonAsync(request.Id);
            return new();
        }
    }
}

