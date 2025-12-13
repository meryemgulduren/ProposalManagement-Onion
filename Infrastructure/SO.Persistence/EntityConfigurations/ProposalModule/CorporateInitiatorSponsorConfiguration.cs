using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SO.Domain.Entities.ProposalModule;

namespace SO.Persistence.EntityConfigurations.ProposalModule
{
    public class CorporateInitiatorSponsorConfiguration : IEntityTypeConfiguration<CorporateInitiatorSponsor>
    {
        public void Configure(EntityTypeBuilder<CorporateInitiatorSponsor> builder)
        {
            builder.ToTable("CorporateInitiatorSponsors");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Role).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
            builder.Property(x => x.Responsibilities).HasMaxLength(4000);
        }
    }
}


