using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SO.Domain.Entities.ProposalModule;

namespace SO.Persistence.EntityConfigurations.ProposalModule
{
    public class CorporateFinalDeliverableConfiguration : IEntityTypeConfiguration<CorporateFinalDeliverable>
    {
        public void Configure(EntityTypeBuilder<CorporateFinalDeliverable> builder)
        {
            builder.ToTable("CorporateFinalDeliverables");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Deliverable).HasMaxLength(300).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(4000);
        }
    }
}


