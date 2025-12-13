using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SO.Domain.Entities.ProposalModule;

namespace SO.Persistence.EntityConfigurations.ProposalModule
{
    public class CorporateProjectApproachConfiguration : IEntityTypeConfiguration<CorporateProjectApproach>
    {
        public void Configure(EntityTypeBuilder<CorporateProjectApproach> builder)
        {
            builder.ToTable("CorporateProjectApproaches");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Phasing).HasMaxLength(4000);
            builder.Property(x => x.OutsourcingPlans).HasMaxLength(4000);
            builder.Property(x => x.Interoperability).HasMaxLength(4000);
        }
    }
}


