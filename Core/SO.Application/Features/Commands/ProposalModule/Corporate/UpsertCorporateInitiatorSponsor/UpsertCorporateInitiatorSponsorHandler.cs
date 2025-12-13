using System.Threading;
using System.Threading.Tasks;
using MediatR;
using SO.Application.Abstractions.Services.ProposalModule;
using SO.Application.DTOs.ProposalModule.Corporate;

namespace SO.Application.Features.Commands.ProposalModule.Corporate.UpsertCorporateInitiatorSponsor
{
    public class UpsertCorporateInitiatorSponsorHandler : IRequestHandler<UpsertCorporateInitiatorSponsorCommand, UpsertCorporateInitiatorSponsorResponse>
    {
        private readonly ICorporateProposalService _service;

        public UpsertCorporateInitiatorSponsorHandler(ICorporateProposalService service)
        {
            _service = service;
        }

        public async Task<UpsertCorporateInitiatorSponsorResponse> Handle(UpsertCorporateInitiatorSponsorCommand request, CancellationToken cancellationToken)
        {
            var dto = new CorporateInitiatorSponsorDto
            {
                ProposalId = request.ProposalId,
                Initiator = request.Initiator != null 
                    ? new InitiatorSponsorItem 
                    { 
                        Name = request.Initiator.Name, 
                        Role = string.IsNullOrWhiteSpace(request.Initiator.Role) ? "Project Initiator" : request.Initiator.Role, 
                        Responsibilities = request.Initiator.Responsibilities 
                    }
                    : null,
                Sponsor = request.Sponsor != null
                    ? new InitiatorSponsorItem 
                    { 
                        Name = request.Sponsor.Name, 
                        Role = string.IsNullOrWhiteSpace(request.Sponsor.Role) ? "Project Sponsor" : request.Sponsor.Role, 
                        Responsibilities = request.Sponsor.Responsibilities 
                    }
                    : null
            };

            await _service.UpsertInitiatorSponsorAsync(dto);
            return new UpsertCorporateInitiatorSponsorResponse { Succeeded = true };
        }
    }
}


