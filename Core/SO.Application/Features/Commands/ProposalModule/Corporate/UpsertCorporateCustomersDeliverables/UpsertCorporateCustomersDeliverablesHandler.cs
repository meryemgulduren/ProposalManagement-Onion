using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using SO.Application.Abstractions.Services.ProposalModule;
using SO.Application.DTOs.ProposalModule.Corporate;

namespace SO.Application.Features.Commands.ProposalModule.Corporate.UpsertCorporateCustomersDeliverables
{
    public class UpsertCorporateCustomersDeliverablesHandler : IRequestHandler<UpsertCorporateCustomersDeliverablesCommand, UpsertCorporateCustomersDeliverablesResponse>
    {
        private readonly ICorporateProposalService _service;
        public UpsertCorporateCustomersDeliverablesHandler(ICorporateProposalService service) { _service = service; }

        public async Task<UpsertCorporateCustomersDeliverablesResponse> Handle(UpsertCorporateCustomersDeliverablesCommand request, CancellationToken cancellationToken)
        {
            var dto = new CorporateCustomersDeliverablesDto
            {
                ProposalId = request.ProposalId,
                Customers = request.Customers?.Select(c => new CustomerBeneficiaryItem { CustomerOrBeneficiary = c.CustomerOrBeneficiary, NeedsAndConcern = c.NeedsAndConcern }).ToList() ?? new System.Collections.Generic.List<CustomerBeneficiaryItem>(),
                FinalDeliverables = request.FinalDeliverables?.Select(d => new FinalDeliverableItem { Deliverable = d.Deliverable, Description = d.Description, PlannedCompletionDate = d.PlannedCompletionDate }).ToList() ?? new System.Collections.Generic.List<FinalDeliverableItem>()
            };

            await _service.UpsertCustomersAndDeliverablesAsync(dto);
            return new UpsertCorporateCustomersDeliverablesResponse { Succeeded = true };
        }
    }
}


