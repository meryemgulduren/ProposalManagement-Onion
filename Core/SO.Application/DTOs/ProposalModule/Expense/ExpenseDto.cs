using System;

namespace SO.Application.DTOs.ProposalModule.Expense
{
    public class ExpenseDto
    {
        public Guid? Id { get; set; }
        public Guid ProposalId { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal? UnitPrice { get; set; }
        public decimal? TotalPrice { get; set; }
        public string CurrencyType { get; set; } = "TL";
        public string Notes { get; set; } = string.Empty;
    }
}

