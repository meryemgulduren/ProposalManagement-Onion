using System;
using System.Collections.Generic;
using SO.Application.DTOs.Dashboard;

namespace SO.Application.DTOs.ProposalModule.Proposal
{
    public class ProposalDetailViewModel
    {
        public SingleProposal Proposal { get; set; } = new SingleProposal();
        public decimal SubTotal { get; set; }
        public decimal VatRate { get; set; } = 0.20m;
        public decimal VatAmount { get; set; }
        public decimal GrandTotal { get; set; }
        public List<BusinessActivityItem> Activities { get; set; } = new List<BusinessActivityItem>();
        public List<ProposalAttachmentItem> Attachments { get; set; } = new List<ProposalAttachmentItem>();
        public List<ProposalNoteDto> Notes { get; set; } = new List<ProposalNoteDto>();
    }

    public class ProposalAttachmentItem
    {
        public Guid Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public long FileSizeInKb { get; set; }
        public DateTime UploadedAt { get; set; }
        public string UploadedBy { get; set; } = string.Empty;
    }

    public class ProposalNoteDto
    {
        public Guid Id { get; set; }
        public string NoteContent { get; set; } = string.Empty;
        public string CreatedByUserName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string Initials { get; set; } = string.Empty;
        public string? CreatedByUserId { get; set; }
    }
}

