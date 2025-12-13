using SO.Domain.Entities.Common;
using System;

namespace SO.Domain.Entities.ProposalModule
{
    public class SubcontractorExpense : BaseEntity
    {
        public Guid ProposalId { get; set; }
        public virtual Proposal Proposal { get; set; } = null!;
        
        public string Category { get; set; } = string.Empty; // SGK, SEYAHAT/ULAŞIM, KONAKLAMA, İSG GİDERLERİ, İŞ KIYAFETLERİ, DİĞER GİDERLER, GENEL GİDERLER
        public string Type { get; set; } = string.Empty; // Türü (kullanıcı tarafından girilir)
        public string? Description { get; set; } // Açıklama/Detay
        public int? Quantity { get; set; } // Kişi Sayısı / Miktar
        public decimal? UnitPrice { get; set; } // Birim Fiyat
        public decimal? TotalPrice { get; set; } // Toplam Ücret
        public string Notes { get; set; } = string.Empty; // Notlar
    }
}

