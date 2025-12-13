using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SO.Application.DTOs.ProposalModule.Proposal
{
    public class SingleProposal
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
        public string ProposalCode { get; set; }
        public string ProposalName { get; set; }
        public string CompanyName { get; set; }
        public string PreparedBy { get; set; }
        public string Status { get; set; }
        public DateTime ProposalDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Currency { get; set; }
        public string? Description { get; set; }
        public string? CreatedById { get; set; }
        
        // Wizard step tracking
        public int CurrentStep { get; set; } = 1;
       
        public string? ProjectDescription { get; set; }
        public int? OfferDurationDays { get; set; }
        public int? DeliveryDurationDays { get; set; }
        public string? OfferOwner { get; set; }
        public string? QuantityValue { get; set; }
        public string? QuantityUnit { get; set; }
        public string? GeneralNote { get; set; }
        public Guid? AddressId { get; set; }
        public Guid? ContactPersonId { get; set; }
        // Müşteri Bilgileri (ContactPerson'dan, yoksa Account'tan)
        public string? CustomerName { get; set; }
        public string? CustomerPhone { get; set; }
        public string? CustomerEmail { get; set; }
        // Müşteri Bilgileri (Address'ten)
        public string? CustomerFax { get; set; }
		public string? CustomerAddress { get; set; }
		// Ticari
		public string? TargetPrice { get; set; }
		public string? PaymentMethod { get; set; }
        public string? PaymentTerm { get; set; }
        public string? CommercialNote { get; set; }
        public DateTime? ValidUntilDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public List<ListCommercialCompetitor> Competitors { get; set; } = new List<ListCommercialCompetitor>();
        public List<ListCommercialPartner> Partners { get; set; } = new List<ListCommercialPartner>();
        public List<ProposalRiskItem> Risks { get; set; } = new List<ProposalRiskItem>();
        public List<TechnicalSectionItem> TechnicalSections { get; set; } = new List<TechnicalSectionItem>();
        public List<WorkBreakdownItem> WorkPlans { get; set; } = new List<WorkBreakdownItem>();
        public List<ExpenseItem> Expenses { get; set; } = new List<ExpenseItem>();
    }

    public class ListCommercialCompetitor
    {
        public string CompanyName { get; set; }
        public decimal? OfferedPrice { get; set; }
        public string? Note { get; set; }
    }

    public class ListCommercialPartner
    {
        public string CompanyName { get; set; }
        public string? Role { get; set; }
        public string? Note { get; set; }
    }

    public class ProposalRiskItem
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool? IsApplicable { get; set; }
    }

    public class TechnicalSectionItem
    {
        public string MainTitle { get; set; } = string.Empty;
        public string SubTitle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class WorkBreakdownItem
    {
        public Guid Id { get; set; }
        public Guid? ParentId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Resources { get; set; }
        public string? SystemKey { get; set; }
        public bool IsSystemRoot { get; set; }
        public string? ResponsiblePersonKey { get; set; }
        public string? ResponsiblePersonName { get; set; }
        public decimal? ResponsibleUnitRate { get; set; }
        public decimal? WorkingHours { get; set; }
        public decimal? OvertimeHours { get; set; }
        public decimal? WeekendHours { get; set; }
        public decimal? PerDiem { get; set; }
        public decimal? TotalAmount { get; set; }
        public int? StartMonth { get; set; }
        public int? DurationMonths { get; set; }
        public List<WorkBreakdownItem> Children { get; set; } = new List<WorkBreakdownItem>();
    }

    public class ExpenseItem
    {
        public string Category { get; set; } = string.Empty;
        public string? Type { get; set; }
        public string? Description { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? TotalPrice { get; set; }
        public string Currency { get; set; } = "TRY";
        public string Source { get; set; } = "Genel";
        public string? Notes { get; set; }
    }
}
