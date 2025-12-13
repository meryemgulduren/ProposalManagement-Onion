using MediatR;

namespace SO.Application.Features.Queries.AccountModule.ContactPerson.GetAllContactPerson
{
    public class GetAllContactPersonQueryRequest : IRequest<GetAllContactPersonQueryResponse>
    {
        public string? CurrentUserId { get; set; }
        public bool IsAdmin { get; set; } = false;
    }
}

