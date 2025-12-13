using MediatR;
using SO.Application.Abstractions.Services.AccountModule;
using System.Threading;
using System.Threading.Tasks;

namespace SO.Application.Features.Queries.AccountModule.ContactPerson.GetByAccountIdContactPerson
{
    public class GetByAccountIdContactPersonQueryHandler : IRequestHandler<GetByAccountIdContactPersonQueryRequest, GetByAccountIdContactPersonQueryResponse>
    {
        private readonly IContactPersonService _contactPersonService;

        public GetByAccountIdContactPersonQueryHandler(IContactPersonService contactPersonService)
        {
            _contactPersonService = contactPersonService;
        }

        public async Task<GetByAccountIdContactPersonQueryResponse> Handle(GetByAccountIdContactPersonQueryRequest request, CancellationToken cancellationToken)
        {
            var contactPersons = await _contactPersonService.GetContactPersonsByAccountIdAsync(request.AccountId.ToString());
            return new() { Result = contactPersons };
        }
    }
}

