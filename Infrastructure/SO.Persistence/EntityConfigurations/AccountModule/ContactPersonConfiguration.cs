using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SO.Domain.Entities.AccountModule;

namespace SO.Persistence.EntityConfigurations.AccountModule
{
    public sealed class ContactPersonConfiguration : IEntityTypeConfiguration<ContactPerson>
    {
        public void Configure(EntityTypeBuilder<ContactPerson> builder)
        {
            builder
                .HasOne(cp => cp.Account)
                .WithMany(a => a.ContactPersons)
                .HasForeignKey(cp => cp.AccountId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(cp => cp.Address)
                .WithMany(ad => ad.ContactPersons)
                .HasForeignKey(cp => cp.AddressId)
                .OnDelete(DeleteBehavior.SetNull);

            builder
                .HasMany(cp => cp.Proposals)
                .WithOne(p => p.ContactPerson)
                .HasForeignKey(p => p.ContactPersonId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Property(cp => cp.Name).IsRequired().HasMaxLength(200);
            builder.Property(cp => cp.Phone).HasMaxLength(50);
            builder.Property(cp => cp.Email).HasMaxLength(200);
            builder.Property(cp => cp.Title).HasMaxLength(100);
        }
    }
}

