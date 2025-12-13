using MediatR;

namespace SO.Application.Features.Queries.AccountModule.ContactPerson.GetByIdContactPerson
{
    public class GetByIdContactPersonQueryRequest : IRequest<GetByIdContactPersonQueryResponse>
    {
        public string Id { get; set; } = string.Empty;
    }
}

