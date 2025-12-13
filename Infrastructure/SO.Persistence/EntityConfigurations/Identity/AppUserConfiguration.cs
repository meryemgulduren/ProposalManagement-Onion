using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SO.Domain.Entities.Identity;

namespace SO.Persistence.EntityConfigurations.Identity
{
    public sealed class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            // AppUser -> Proposal (CreatedById shadow FK)
            builder
                .HasMany(u => u.CreatedProposals)
                .WithOne()
                .HasForeignKey("CreatedById")
                .OnDelete(DeleteBehavior.Restrict);

            // AppUser -> Account (ManagedById shadow FK)
            builder
                .HasMany(u => u.ManagedAccounts)
                .WithOne()
                .HasForeignKey("ManagedById")
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}


