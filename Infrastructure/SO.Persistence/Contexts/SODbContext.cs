using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SO.Domain.Entities.AccountModule;
using SO.Domain.Entities.Common;
using SO.Domain.Entities.Identity;
using SO.Domain.Entities.ProposalModule;
using System;
using Microsoft.AspNetCore.Http;
using System.Threading;
using System.Threading.Tasks;

namespace SO.Persistence.Contexts
{
    // IdentityDbContext'i AppUser ve AppRole ile birlikte kullanacağımızı belirtiyoruz.
    public class SODbContext : IdentityDbContext<AppUser, AppRole, string>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SODbContext(DbContextOptions options, IHttpContextAccessor httpContextAccessor) : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        // Domain katmanında oluşturduğumuz tüm entity'ler için DbSet'ler
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<ContactPerson> ContactPersons { get; set; }
        public DbSet<Proposal> Proposals { get; set; }
        public DbSet<CompetitionCompany> CompetitionCompanies { get; set; }
        public DbSet<BusinessPartner> BusinessPartners { get; set; }
        public DbSet<ProposalRisk> ProposalRisks { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<SubcontractorExpense> SubcontractorExpenses { get; set; }
        public DbSet<UnplannedExpense> UnplannedExpenses { get; set; }
        public DbSet<WorkPlanItem> WorkPlanItems { get; set; }
        public DbSet<ProposalNote> ProposalNotes { get; set; }
        public DbSet<ProposalAttachment> ProposalAttachments { get; set; }
        public DbSet<CorporateProposalSummary> CorporateProposalSummaries { get; set; }
        public DbSet<CorporateBusinessObjective> CorporateBusinessObjectives { get; set; }
        public DbSet<CorporateInitiatorSponsor> CorporateInitiatorSponsors { get; set; }
        public DbSet<CorporateCustomerBeneficiary> CorporateCustomerBeneficiaries { get; set; }
        public DbSet<CorporateFinalDeliverable> CorporateFinalDeliverables { get; set; }
        public DbSet<CorporateProjectApproach> CorporateProjectApproaches { get; set; }
        public DbSet<CorporateProjectTimeframe> CorporateProjectTimeframes { get; set; }
        public DbSet<CorporateResourceRequirement> CorporateResourceRequirements { get; set; }
        public DbSet<CorporateSuccessCriteria> CorporateSuccessCriterias { get; set; }
        public DbSet<CorporateCriticalSuccessFactor> CorporateCriticalSuccessFactors { get; set; }
        public DbSet<TechnicalSection> TechnicalSections { get; set; }
        
        // Permission system
        public DbSet<AppPermission> Permissions { get; set; }
        public DbSet<PermissionRole> PermissionRoles { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Identity tabloları (AspNetUsers vb.)
            base.OnModelCreating(builder);

            // Tüm entity configuration'ları uygula
            builder.ApplyConfigurationsFromAssembly(typeof(SODbContext).Assembly);

        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var datas = ChangeTracker.Entries<BaseEntity>();
            var currentUserId = GetCurrentUserId();

            foreach (var data in datas)
            {
                switch (data.State)
                {
                    case EntityState.Added:
                        data.Entity.CreatedDate = DateTime.UtcNow;
                        data.Entity.CreatedById = currentUserId;
                        break;
                    case EntityState.Modified:
                        data.Entity.ModifiedDate = DateTime.UtcNow;
                        data.Entity.ModifiedById = currentUserId;
                        break;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }

        private string? GetCurrentUserId()
        {
            try
            {
                var user = _httpContextAccessor?.HttpContext?.User;
                if (user?.Identity?.IsAuthenticated == true)
                {
                    // NameIdentifier claim'ini kullan (Identity'de bu genellikle user ID'dir)
                    var nameIdentifier = user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                    if (!string.IsNullOrEmpty(nameIdentifier))
                    {
                        System.Diagnostics.Debug.WriteLine($"SODbContext.GetCurrentUserId: Found user ID: {nameIdentifier}");
                        return nameIdentifier;
                    }
                    
                    // Debug: Tüm claim'leri yazdır
                    System.Diagnostics.Debug.WriteLine("SODbContext.GetCurrentUserId: No NameIdentifier found, checking all claims:");
                    foreach (var claim in user.Claims)
                    {
                        System.Diagnostics.Debug.WriteLine($"Claim: {claim.Type} = {claim.Value}");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SODbContext.GetCurrentUserId: Error: {ex.Message}");
            }
            return null;
        }
    }
}

