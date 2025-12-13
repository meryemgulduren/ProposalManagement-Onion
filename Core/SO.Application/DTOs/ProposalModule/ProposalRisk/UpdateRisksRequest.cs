using System.ComponentModel.DataAnnotations;

namespace SO.Application.DTOs.ProposalModule.ProposalRisk
{
    public class UpdateRisksRequest
    {
        [Required]
        public string ProposalId { get; set; } = string.Empty;
        
        public string Risks { get; set; } = string.Empty;
    }
}

