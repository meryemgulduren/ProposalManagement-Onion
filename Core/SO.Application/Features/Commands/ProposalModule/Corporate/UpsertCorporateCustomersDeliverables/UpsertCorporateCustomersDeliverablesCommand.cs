using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MediatR;

namespace SO.Application.Features.Commands.ProposalModule.Corporate.UpsertCorporateCustomersDeliverables
{
    public class UpsertCorporateCustomersDeliverablesCommand : IRequest<UpsertCorporateCustomersDeliverablesResponse>
    {
        [Required]
        public string ProposalId { get; set; } = string.Empty;

        public List<CustomerModel> Customers { get; set; } = new();
        public List<DeliverableModel> FinalDeliverables { get; set; } = new();
    }

    public class CustomerModel
    {
        [Required]
        [StringLength(200)]
        public string CustomerOrBeneficiary { get; set; } = string.Empty;

        [StringLength(4000)]
        public string? NeedsAndConcern { get; set; }
    }

    public class DeliverableModel
    {
        [Required]
        [StringLength(300)]
        public string Deliverable { get; set; } = string.Empty;
        [StringLength(4000)]
        public string? Description { get; set; }
        public DateTime? PlannedCompletionDate { get; set; }
    }
}


