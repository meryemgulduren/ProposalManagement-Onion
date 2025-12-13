using System.ComponentModel.DataAnnotations;
using SO.Domain.Entities.Common;

namespace SO.Domain.Entities.ProposalModule
{
    public class TechnicalSection : BaseEntity
    {
        [Required]
        public Guid ProposalId { get; set; }
        
        [Required]
        [StringLength(200)]
        public string MainTitle { get; set; } = string.Empty;
        
        [Required]
        [StringLength(200)]
        public string SubTitle { get; set; } = string.Empty;
        
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;
        
        // Navigation property
        public virtual Proposal Proposal { get; set; } = null!;
    }
}
