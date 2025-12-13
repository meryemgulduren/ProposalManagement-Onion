using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SO.Domain.Entities.AccountModule;

namespace SO.Persistence.EntityConfigurations.AccountModule
{
    public sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder
                .HasMany(a => a.Addresses)
                .WithOne(ad => ad.Account)
                .HasForeignKey(ad => ad.AccountId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(a => a.ContactPersons)
                .WithOne(cp => cp.Account)
                .HasForeignKey(cp => cp.AccountId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(a => a.Proposals)
                .WithOne(p => p.Account)
                .HasForeignKey(p => p.AccountId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(a => a.CompanyName).IsRequired();
            builder.Property(a => a.Email).IsRequired();
        }
    }
}


