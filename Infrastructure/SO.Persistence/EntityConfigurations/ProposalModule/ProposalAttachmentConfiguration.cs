using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SO.Domain.Entities.ProposalModule;

namespace SO.Persistence.EntityConfigurations.ProposalModule
{
    public class ProposalAttachmentConfiguration : IEntityTypeConfiguration<ProposalAttachment>
    {
        public void Configure(EntityTypeBuilder<ProposalAttachment> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.FileName).IsRequired().HasMaxLength(500);
            builder.Property(e => e.OriginalFileName).IsRequired().HasMaxLength(500);
            builder.Property(e => e.FilePath).IsRequired().HasMaxLength(1000);
            builder.Property(e => e.FileType).HasMaxLength(100);
            builder.Property(e => e.Description).HasMaxLength(1000);

            builder.HasOne(e => e.Proposal)
                .WithMany(p => p.Attachments)
                .HasForeignKey(e => e.ProposalId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

