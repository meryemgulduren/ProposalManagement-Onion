using System.ComponentModel.DataAnnotations;
using MediatR;

namespace SO.Application.Features.Commands.ProposalModule.Corporate.UpsertCorporateInitiatorSponsor
{
    public class UpsertCorporateInitiatorSponsorCommand : IRequest<UpsertCorporateInitiatorSponsorResponse>
    {
        [Required]
        public string ProposalId { get; set; } = string.Empty;

        [Required]
        public InitiatorSponsorModel Initiator { get; set; } = new();

        [Required]
        public InitiatorSponsorModel Sponsor { get; set; } = new();
    }

    public class InitiatorSponsorModel
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [StringLength(100)]
        public string Role { get; set; } = string.Empty;

        [StringLength(4000)]
        public string? Responsibilities { get; set; }
    }
}


