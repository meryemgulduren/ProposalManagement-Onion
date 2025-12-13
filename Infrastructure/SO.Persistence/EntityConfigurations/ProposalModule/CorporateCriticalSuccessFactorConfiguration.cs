using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SO.Domain.Entities.ProposalModule;

namespace SO.Persistence.EntityConfigurations.ProposalModule
{
    public class CorporateCriticalSuccessFactorConfiguration : IEntityTypeConfiguration<CorporateCriticalSuccessFactor>
    {
        public void Configure(EntityTypeBuilder<CorporateCriticalSuccessFactor> builder)
        {
            builder.ToTable("CorporateCriticalSuccessFactors");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Factor).HasMaxLength(300).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(2000);
        }
    }
}


