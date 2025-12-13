using MediatR;
using System;

namespace SO.Application.Features.Queries.AccountModule.ContactPerson.GetByAccountIdContactPerson
{
    public class GetByAccountIdContactPersonQueryRequest : IRequest<GetByAccountIdContactPersonQueryResponse>
    {
        public Guid AccountId { get; set; }
    }
}

