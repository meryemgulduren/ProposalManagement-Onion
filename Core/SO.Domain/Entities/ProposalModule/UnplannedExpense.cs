using SO.Domain.Entities.Common;
using System;

namespace SO.Domain.Entities.ProposalModule
{
    public class UnplannedExpense : BaseEntity
    {
        public Guid ProposalId { get; set; }
        public virtual Proposal Proposal { get; set; } = null!;
        
        public string ExpenseType { get; set; } = string.Empty; // Gider Çeşiti
        public string Description { get; set; } = string.Empty; // Gider Açıklaması
        public decimal? PlannedCost { get; set; } // Planlanan Maliyet
        public string PlannedCurrency { get; set; } = "TL"; // Planlanan Döviz Türü
        public decimal? ActualCost { get; set; } // Gerçekleşen Maliyet
        public string ActualCurrency { get; set; } = "TL"; // Gerçekleşen Döviz Türü
        public string Reason { get; set; } = string.Empty; // Sebebi
        public DateTime? ExpenseDate { get; set; } // Tarih
        public string RequestedBy { get; set; } = string.Empty; // Talep Eden
    }
}
