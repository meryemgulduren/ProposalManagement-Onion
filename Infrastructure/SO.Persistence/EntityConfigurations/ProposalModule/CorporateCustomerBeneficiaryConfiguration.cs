using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SO.Domain.Entities.ProposalModule;

namespace SO.Persistence.EntityConfigurations.ProposalModule
{
    public class CorporateCustomerBeneficiaryConfiguration : IEntityTypeConfiguration<CorporateCustomerBeneficiary>
    {
        public void Configure(EntityTypeBuilder<CorporateCustomerBeneficiary> builder)
        {
            builder.ToTable("CorporateCustomerBeneficiaries");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CustomerOrBeneficiary).HasMaxLength(200).IsRequired();
            builder.Property(x => x.NeedsAndConcern).HasMaxLength(4000);
        }
    }
}


