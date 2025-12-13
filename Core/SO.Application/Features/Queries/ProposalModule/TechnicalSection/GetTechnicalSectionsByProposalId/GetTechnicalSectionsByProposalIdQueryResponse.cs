using SO.Application.DTOs.ProposalModule.TechnicalSection;

namespace SO.Application.Features.Queries.ProposalModule.TechnicalSection.GetTechnicalSectionsByProposalId
{
    public class GetTechnicalSectionsByProposalIdQueryResponse
    {
        public List<TechnicalSectionDto> Result { get; set; } = new List<TechnicalSectionDto>();
    }
}
