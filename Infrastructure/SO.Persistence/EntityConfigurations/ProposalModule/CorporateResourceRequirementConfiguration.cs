using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SO.Domain.Entities.ProposalModule;

namespace SO.Persistence.EntityConfigurations.ProposalModule
{
    public class CorporateResourceRequirementConfiguration : IEntityTypeConfiguration<CorporateResourceRequirement>
    {
        public void Configure(EntityTypeBuilder<CorporateResourceRequirement> builder)
        {
            builder.ToTable("CorporateResourceRequirements");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Resource).HasMaxLength(200).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(1000);
        }
    }
}


