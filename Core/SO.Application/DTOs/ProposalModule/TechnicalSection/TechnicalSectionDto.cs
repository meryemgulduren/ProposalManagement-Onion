namespace SO.Application.DTOs.ProposalModule.TechnicalSection
{
    public class TechnicalSectionDto
    {
        public Guid Id { get; set; }
        public Guid ProposalId { get; set; }
        public string MainTitle { get; set; } = string.Empty;
        public string SubTitle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
    }
}
