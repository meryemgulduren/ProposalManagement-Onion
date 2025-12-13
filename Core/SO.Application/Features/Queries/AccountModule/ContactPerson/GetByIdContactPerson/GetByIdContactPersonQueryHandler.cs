using MediatR;
using SO.Application.Abstractions.Services.AccountModule;
using System.Threading;
using System.Threading.Tasks;

namespace SO.Application.Features.Queries.AccountModule.ContactPerson.GetByIdContactPerson
{
    public class GetByIdContactPersonQueryHandler : IRequestHandler<GetByIdContactPersonQueryRequest, GetByIdContactPersonQueryResponse>
    {
        private readonly IContactPersonService _contactPersonService;

        public GetByIdContactPersonQueryHandler(IContactPersonService contactPersonService)
        {
            _contactPersonService = contactPersonService;
        }

        public async Task<GetByIdContactPersonQueryResponse> Handle(GetByIdContactPersonQueryRequest request, CancellationToken cancellationToken)
        {
            var contactPerson = await _contactPersonService.GetContactPersonByIdAsync(request.Id);
            return new() { Result = contactPerson };
        }
    }
}

