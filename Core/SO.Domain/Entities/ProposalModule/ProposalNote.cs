using SO.Domain.Entities.Common;
using System;

namespace SO.Domain.Entities.ProposalModule
{
    public class ProposalNote : BaseEntity
    {
        public Guid ProposalId { get; set; }
        public string NoteContent { get; set; } = string.Empty;
        public string? CreatedByUserId { get; set; }
        public string CreatedByUserName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual Proposal Proposal { get; set; } = null!;
    }
}

