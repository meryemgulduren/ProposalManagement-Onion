using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SO.Domain.Entities.ProposalModule;

namespace SO.Persistence.EntityConfigurations.ProposalModule
{
    public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
    {
        public void Configure(EntityTypeBuilder<Expense> builder)
        {
            builder.ToTable("Expenses");
            
            builder.HasKey(e => e.Id);
            
            builder.Property(e => e.Category)
                .IsRequired()
                .HasMaxLength(100);
            
            builder.Property(e => e.Type)
                .HasMaxLength(200);
            
            builder.Property(e => e.Description)
                .HasMaxLength(500);
            
            builder.Property(e => e.UnitPrice)
                .HasColumnType("decimal(18,2)");
            
            builder.Property(e => e.TotalPrice)
                .HasColumnType("decimal(18,2)");
            
            builder.Property(e => e.CurrencyType)
                .IsRequired()
                .HasMaxLength(10);
            
            builder.Property(e => e.Notes)
                .HasMaxLength(1000);
            
            builder.HasOne(e => e.Proposal)
                .WithMany(p => p.Expenses)
                .HasForeignKey(e => e.ProposalId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

