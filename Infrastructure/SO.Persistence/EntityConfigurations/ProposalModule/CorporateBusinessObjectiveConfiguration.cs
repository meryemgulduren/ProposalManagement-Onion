using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SO.Domain.Entities.ProposalModule;

namespace SO.Persistence.EntityConfigurations.ProposalModule
{
    public class CorporateBusinessObjectiveConfiguration : IEntityTypeConfiguration<CorporateBusinessObjective>
    {
        public void Configure(EntityTypeBuilder<CorporateBusinessObjective> builder)
        {
            builder.ToTable("CorporateBusinessObjectives");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Objective).HasMaxLength(1000).IsRequired();
            builder.Property(x => x.AlignmentWithStrategicInitiatives).HasMaxLength(2000);
        }
    }
}


