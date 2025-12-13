namespace SO.Application.Features.Commands.ProposalModule.Corporate.UpsertCorporateProjectSummary
{
    public class UpsertCorporateProjectSummaryResponse
    {
        public bool Succeeded { get; set; }
        public string Id { get; set; } = string.Empty;
        public string? Message { get; set; }
    }
}


