using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MediatR;

namespace SO.Application.Features.Commands.ProposalModule.Corporate.UpsertCorporateProjectSummary
{
    public class UpsertCorporateProjectSummaryCommand : IRequest<UpsertCorporateProjectSummaryResponse>
    {
        [Required]
        public string ProposalId { get; set; } = string.Empty;

        [Required]
        [StringLength(4000)]
        public string? ProjectDescription { get; set; }

        [StringLength(4000)]
        public string? StatementOfNeedOrOpportunity { get; set; }

        public List<BusinessObjectiveModel> BusinessObjectives { get; set; } = new();
    }

    public class BusinessObjectiveModel
    {
        [Required]
        [StringLength(1000)]
        public string Objective { get; set; } = string.Empty;

        [StringLength(2000)]
        public string Alignment { get; set; } = string.Empty;
    }
}


