using MediatR;

namespace SO.Application.Features.Commands.AccountModule.ContactPerson.DeleteContactPerson
{
    public class DeleteContactPersonCommandRequest : IRequest<DeleteContactPersonCommandResponse>
    {
        public string Id { get; set; } = string.Empty;
    }
}

