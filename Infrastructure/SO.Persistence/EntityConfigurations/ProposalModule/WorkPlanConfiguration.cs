using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SO.Domain.Entities.ProposalModule;

namespace SO.Persistence.EntityConfigurations.ProposalModule
{
    public class WorkPlanConfiguration : IEntityTypeConfiguration<WorkPlanItem>
    {
        public void Configure(EntityTypeBuilder<WorkPlanItem> builder)
        {
            builder.ToTable("WorkPlanItems");

            builder.HasKey(wp => wp.Id);

            builder.Property(wp => wp.Code)
                .IsRequired()
                .HasMaxLength(32);

            builder.Property(wp => wp.Description)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(wp => wp.Resources)
                .HasMaxLength(200);

            builder.Property(wp => wp.WorkingHours)
                .HasColumnType("decimal(18,2)");

            builder.Property(wp => wp.OvertimeHours)
                .HasColumnType("decimal(18,2)");

            builder.Property(wp => wp.WeekendHours)
                .HasColumnType("decimal(18,2)");

            builder.Property(wp => wp.PerDiem)
                .HasColumnType("decimal(18,2)");

            builder.Property(wp => wp.UnitRate)
                .HasColumnType("decimal(18,2)");

            builder.Property(wp => wp.TotalAmount)
                .HasColumnType("decimal(18,2)");

            builder.Property(wp => wp.ResponsibleKey)
                .HasMaxLength(64);

            builder.Property(wp => wp.ResponsibleName)
                .HasMaxLength(150);

            builder.Property(wp => wp.SystemKey)
                .HasMaxLength(64);

            builder.Property(wp => wp.IsSystemRoot)
                .HasDefaultValue(false);

            builder.Property(wp => wp.DisplayOrder)
                .HasDefaultValue(0);

            builder.HasOne(wp => wp.Proposal)
                .WithMany(p => p.WorkPlanItems)
                .HasForeignKey(wp => wp.ProposalId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(wp => wp.Parent)
                .WithMany(p => p.Children)
                .HasForeignKey(wp => wp.ParentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
