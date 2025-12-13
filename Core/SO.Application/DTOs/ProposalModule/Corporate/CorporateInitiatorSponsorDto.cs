namespace SO.Application.DTOs.ProposalModule.Corporate
{
    public class CorporateInitiatorSponsorDto
    {
        public string ProposalId { get; set; } = string.Empty;
        public InitiatorSponsorItem Initiator { get; set; } = new();
        public InitiatorSponsorItem Sponsor { get; set; } = new();
    }

    public class InitiatorSponsorItem
    {
        public string Role { get; set; } = string.Empty; // e.g., Project Initiator / Project Sponsor
        public string Name { get; set; } = string.Empty;
        public string? Responsibilities { get; set; }
    }
}


