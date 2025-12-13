using MediatR;
using SO.Application.DTOs.ProposalModule.TechnicalSection;
using SO.Application.Repositories;
using Microsoft.EntityFrameworkCore;
using SO.Domain.Entities.ProposalModule;
using TechnicalSectionEntity = SO.Domain.Entities.ProposalModule.TechnicalSection;

namespace SO.Application.Features.Queries.ProposalModule.TechnicalSection.GetTechnicalSectionsByProposalId
{
    public class GetTechnicalSectionsByProposalIdQueryHandler : IRequestHandler<GetTechnicalSectionsByProposalIdQueryRequest, GetTechnicalSectionsByProposalIdQueryResponse>
    {
        private readonly IReadRepository<TechnicalSectionEntity> _readRepository;

        public GetTechnicalSectionsByProposalIdQueryHandler(IReadRepository<TechnicalSectionEntity> readRepository)
        {
            _readRepository = readRepository;
        }

        public async Task<GetTechnicalSectionsByProposalIdQueryResponse> Handle(GetTechnicalSectionsByProposalIdQueryRequest request, CancellationToken cancellationToken)
        {
            var technicalSections = await _readRepository.GetWhere(ts => ts.ProposalId == request.ProposalId, tracking: false)
                .Select(ts => new TechnicalSectionDto
                {
                    Id = ts.Id,
                    ProposalId = ts.ProposalId,
                    MainTitle = ts.MainTitle,
                    SubTitle = ts.SubTitle,
                    Description = ts.Description,
                    CreatedDate = ts.CreatedDate,
                    ModifiedDate = ts.ModifiedDate
                })
                .ToListAsync(cancellationToken);

            return new GetTechnicalSectionsByProposalIdQueryResponse
            {
                Result = technicalSections
            };
        }
    }
}
