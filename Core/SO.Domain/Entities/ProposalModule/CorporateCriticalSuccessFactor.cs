using System;
using SO.Domain.Entities.Common;

namespace SO.Domain.Entities.ProposalModule
{
    public class CorporateCriticalSuccessFactor : BaseEntity
    {
        public Guid ProposalId { get; set; }
        public string Factor { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}


