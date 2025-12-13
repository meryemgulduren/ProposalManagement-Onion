using MediatR;
using SO.Application.DTOs.ProposalModule.TechnicalSection;

namespace SO.Application.Features.Commands.ProposalModule.TechnicalSection.CreateTechnicalSection
{
    public class CreateTechnicalSectionCommandRequest : IRequest<CreateTechnicalSectionCommandResponse>
    {
        public Guid ProposalId { get; set; }
        public string MainTitle { get; set; } = string.Empty;
        public string SubTitle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
