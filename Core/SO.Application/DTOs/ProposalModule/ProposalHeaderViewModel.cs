namespace SO.Application.DTOs.ProposalModule
{
    public class ProposalHeaderViewModel
    {
        public Guid Id { get; set; }
        public string ProposalCode { get; set; } = string.Empty;
        public string ProposalName { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string PreparedBy { get; set; } = string.Empty;
        public string? CreatedByUserName { get; set; }
    }
}


