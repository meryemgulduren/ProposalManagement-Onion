using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SO.Domain.Entities.AccountModule;
using SO.Domain.Entities.ProposalModule;

namespace SO.Persistence.EntityConfigurations.ProposalModule
{
    public sealed class ProposalConfiguration : IEntityTypeConfiguration<Proposal>
    {
        public void Configure(EntityTypeBuilder<Proposal> builder)
        {
            builder
                .HasOne(p => p.Account)
                .WithMany(a => a.Proposals)
                .HasForeignKey(p => p.AccountId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne<Address>()
                .WithMany()
                .HasForeignKey(p => p.AddressId)
                .OnDelete(DeleteBehavior.SetNull);

            builder
                .HasMany(p => p.CompetitionCompanies)
                .WithOne(cc => cc.Proposal)
                .HasForeignKey(cc => cc.ProposalId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(p => p.BusinessPartners)
                .WithOne(bp => bp.Proposal)
                .HasForeignKey(bp => bp.ProposalId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(p => p.ProposalRisks)
                .WithOne(pr => pr.Proposal)
                .HasForeignKey(pr => pr.ProposalId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(p => p.ProposalCode).IsRequired();
        }
    }
}


