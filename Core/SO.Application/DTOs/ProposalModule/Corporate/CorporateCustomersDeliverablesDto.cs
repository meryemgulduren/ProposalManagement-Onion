using System;
using System.Collections.Generic;

namespace SO.Application.DTOs.ProposalModule.Corporate
{
    public class CorporateCustomersDeliverablesDto
    {
        public string ProposalId { get; set; } = string.Empty;
        public List<CustomerBeneficiaryItem> Customers { get; set; } = new();
        public List<FinalDeliverableItem> FinalDeliverables { get; set; } = new();
    }

    public class CustomerBeneficiaryItem
    {
        public string CustomerOrBeneficiary { get; set; } = string.Empty;
        public string? NeedsAndConcern { get; set; }
    }

    public class FinalDeliverableItem
    {
        public string Deliverable { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime? PlannedCompletionDate { get; set; }
    }
}


