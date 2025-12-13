using System;

namespace SO.Application.DTOs.ProposalModule.SubcontractorExpense
{
    public class SubcontractorExpenseDto
    {
        public Guid? Id { get; set; }
        public Guid ProposalId { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? Quantity { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? TotalPrice { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}

