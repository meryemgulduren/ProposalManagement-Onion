using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using SO.Application.Abstractions.Services.ProposalModule;
using SO.Application.DTOs.ProposalModule.Corporate;

namespace SO.Application.Features.Commands.ProposalModule.Corporate.UpsertCorporateProjectSummary
{
    public class UpsertCorporateProjectSummaryHandler : IRequestHandler<UpsertCorporateProjectSummaryCommand, UpsertCorporateProjectSummaryResponse>
    {
        private readonly ICorporateProposalService _service;

        public UpsertCorporateProjectSummaryHandler(ICorporateProposalService service)
        {
            _service = service;
        }

        public async Task<UpsertCorporateProjectSummaryResponse> Handle(UpsertCorporateProjectSummaryCommand request, CancellationToken cancellationToken)
        {
            var dto = new CorporateProposalSummaryDto
            {
                ProposalId = request.ProposalId,
                ProjectDescription = request.ProjectDescription,
                StatementOfNeedOrOpportunity = request.StatementOfNeedOrOpportunity,
                BusinessObjectives = request.BusinessObjectives.Select(x => new CorporateBusinessObjectiveDto
                {
                    Objective = x.Objective,
                    Alignment = x.Alignment
                }).ToList()
            };

            var id = await _service.UpsertProjectSummaryAsync(dto);
            return new UpsertCorporateProjectSummaryResponse { Id = id, Succeeded = true };
        }
    }
}


