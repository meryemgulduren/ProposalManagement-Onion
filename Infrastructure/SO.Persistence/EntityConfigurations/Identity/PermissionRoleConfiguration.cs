using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SO.Domain.Entities.Identity;

namespace SO.Persistence.EntityConfigurations.Identity
{
    public sealed class PermissionRoleConfiguration : IEntityTypeConfiguration<PermissionRole>
    {
        public void Configure(EntityTypeBuilder<PermissionRole> builder)
        {
            builder
                .HasOne(pr => pr.Permission)
                .WithMany(p => p.PermissionRoles)
                .HasForeignKey(pr => pr.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(pr => pr.Role)
                .WithMany()
                .HasForeignKey(pr => pr.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasIndex(pr => new { pr.PermissionId, pr.RoleId })
                .IsUnique();
        }
    }
}


