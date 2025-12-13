using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SO.Domain.Entities.ProposalModule;

namespace SO.Persistence.EntityConfigurations.ProposalModule
{
    public class CorporateProposalSummaryConfiguration : IEntityTypeConfiguration<CorporateProposalSummary>
    {
        public void Configure(EntityTypeBuilder<CorporateProposalSummary> builder)
        {
            builder.ToTable("CorporateProposalSummaries");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ProjectDescription).HasMaxLength(4000);
            builder.Property(x => x.StatementOfNeedOrOpportunity).HasMaxLength(4000);

            builder.HasOne(x => x.Proposal)
                .WithMany()
                .HasForeignKey(x => x.ProposalId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.BusinessObjectives)
                .WithOne(x => x.CorporateProposalSummary)
                .HasForeignKey(x => x.CorporateProposalSummaryId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}


