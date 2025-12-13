using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SO.Domain.Entities.ProposalModule;

namespace SO.Persistence.EntityConfigurations.ProposalModule
{
    public class UnplannedExpenseConfiguration : IEntityTypeConfiguration<UnplannedExpense>
    {
        public void Configure(EntityTypeBuilder<UnplannedExpense> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.ExpenseType).IsRequired().HasMaxLength(100);
            builder.Property(e => e.Description).IsRequired().HasMaxLength(500);
            builder.Property(e => e.PlannedCost).HasColumnType("decimal(18,2)");
            builder.Property(e => e.PlannedCurrency).IsRequired().HasMaxLength(10);
            builder.Property(e => e.ActualCost).HasColumnType("decimal(18,2)");
            builder.Property(e => e.ActualCurrency).IsRequired().HasMaxLength(10);
            builder.Property(e => e.Reason).HasMaxLength(500);
            builder.Property(e => e.RequestedBy).HasMaxLength(100);

            builder.HasOne(e => e.Proposal)
                .WithMany(p => p.UnplannedExpenses)
                .HasForeignKey(e => e.ProposalId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
