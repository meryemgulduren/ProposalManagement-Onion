namespace SO.Application.Features.Commands.ProposalModule.TechnicalSection.CreateTechnicalSection
{
    public class CreateTechnicalSectionCommandResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public Guid? TechnicalSectionId { get; set; }
    }
}
