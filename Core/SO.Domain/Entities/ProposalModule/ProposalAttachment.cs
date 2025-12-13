using SO.Domain.Entities.Common;
using System;

namespace SO.Domain.Entities.ProposalModule
{
    public class ProposalAttachment : BaseEntity
    {
        public Guid ProposalId { get; set; }
        public virtual Proposal Proposal { get; set; } = null!;
        
        public string FileName { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public long FileSizeInBytes { get; set; }
        public string? Description { get; set; }
    }
}

