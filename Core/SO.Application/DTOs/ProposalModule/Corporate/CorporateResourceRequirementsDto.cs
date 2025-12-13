using System.Collections.Generic;

namespace SO.Application.DTOs.ProposalModule.Corporate
{
    public class CorporateResourceRequirementsDto
    {
        public string ProposalId { get; set; } = string.Empty;
        public List<ResourceRequirementItem> Requirements { get; set; } = new();
    }

    public class ResourceRequirementItem
    {
        public string Resource { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}


