using SO.Domain.Entities.Common;
using System;

namespace SO.Domain.Entities.ProposalModule
{
    public class Expense : BaseEntity
    {
        public Guid ProposalId { get; set; }
        public virtual Proposal Proposal { get; set; } = null!;
        
        public string Category { get; set; } = string.Empty; // Nakılye, Seyahat/Ulaşım, vb.
        public string Type { get; set; } = string.Empty; // Türü
        public string Description { get; set; } = string.Empty; // Miktar/Km
        public decimal? UnitPrice { get; set; } // Birim Fiyat
        public decimal? TotalPrice { get; set; } // Toplam Ücret
        public string CurrencyType { get; set; } = "TL"; // Döviz Türü (TL, USD, EUR)
        public string Notes { get; set; } = string.Empty; // Açıklama
    }
}

