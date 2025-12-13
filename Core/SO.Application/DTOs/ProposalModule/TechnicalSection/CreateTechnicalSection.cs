using System.ComponentModel.DataAnnotations;

namespace SO.Application.DTOs.ProposalModule.TechnicalSection
{
    public class CreateTechnicalSection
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
    }
}
