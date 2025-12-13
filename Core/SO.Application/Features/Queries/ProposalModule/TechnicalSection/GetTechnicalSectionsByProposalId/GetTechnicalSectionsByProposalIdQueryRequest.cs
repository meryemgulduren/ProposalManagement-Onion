using MediatR;

namespace SO.Application.Features.Queries.ProposalModule.TechnicalSection.GetTechnicalSectionsByProposalId
{
    public class GetTechnicalSectionsByProposalIdQueryRequest : IRequest<GetTechnicalSectionsByProposalIdQueryResponse>
    {
        public Guid ProposalId { get; set; }
    }
}
