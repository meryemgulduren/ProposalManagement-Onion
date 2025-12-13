using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SO.Domain.Entities.ProposalModule;

namespace SO.Persistence.EntityConfigurations.ProposalModule
{
    public class SubcontractorExpenseConfiguration : IEntityTypeConfiguration<SubcontractorExpense>
    {
        public void Configure(EntityTypeBuilder<SubcontractorExpense> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Category).IsRequired().HasMaxLength(100);
            builder.Property(e => e.Type).IsRequired().HasMaxLength(250);
            builder.Property(e => e.Description).HasMaxLength(500);
            builder.Property(e => e.Quantity).HasColumnType("int");
            builder.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
            builder.Property(e => e.TotalPrice).HasColumnType("decimal(18,2)");
            builder.Property(e => e.Notes).HasMaxLength(1000);

            builder.HasOne(e => e.Proposal)
                .WithMany(p => p.SubcontractorExpenses)
                .HasForeignKey(e => e.ProposalId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

