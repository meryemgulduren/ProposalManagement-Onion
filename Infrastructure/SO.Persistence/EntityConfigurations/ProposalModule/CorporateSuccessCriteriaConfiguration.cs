using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SO.Domain.Entities.ProposalModule;

namespace SO.Persistence.EntityConfigurations.ProposalModule
{
    public class CorporateSuccessCriteriaConfiguration : IEntityTypeConfiguration<CorporateSuccessCriteria>
    {
        public void Configure(EntityTypeBuilder<CorporateSuccessCriteria> builder)
        {
            builder.ToTable("CorporateSuccessCriterias");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Criteria).HasMaxLength(4000);
        }
    }
}


