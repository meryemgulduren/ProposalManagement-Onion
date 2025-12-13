using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SO.Domain.Entities.ProposalModule;

namespace SO.Persistence.EntityConfigurations.ProposalModule
{
    public class CorporateProjectTimeframeConfiguration : IEntityTypeConfiguration<CorporateProjectTimeframe>
    {
        public void Configure(EntityTypeBuilder<CorporateProjectTimeframe> builder)
        {
            builder.ToTable("CorporateProjectTimeframes");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Activity).HasMaxLength(300).IsRequired();
            builder.Property(x => x.Rationale).HasMaxLength(1000);
        }
    }
}


