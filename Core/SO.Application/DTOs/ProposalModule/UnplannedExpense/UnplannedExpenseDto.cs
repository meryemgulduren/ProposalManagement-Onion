using System;
using System.ComponentModel.DataAnnotations;

namespace SO.Application.DTOs.ProposalModule.UnplannedExpense
{
    public class UnplannedExpenseDto
    {
        public Guid? Id { get; set; }
        [Required]
        public Guid ProposalId { get; set; }
        [Required]
        public string ExpenseType { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        public decimal? PlannedCost { get; set; }
        public string PlannedCurrency { get; set; } = "TL";
        public decimal? ActualCost { get; set; }
        public string ActualCurrency { get; set; } = "TL";
        public string Reason { get; set; } = string.Empty;
        public DateTime? ExpenseDate { get; set; }
        public string RequestedBy { get; set; } = string.Empty;
    }
}
