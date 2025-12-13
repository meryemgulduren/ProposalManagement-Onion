using System;
using System.Collections.Generic;

namespace SO.Application.DTOs.ProposalModule.Corporate
{
    public class CorporateProposalSummaryDto
    {
        public string ProposalId { get; set; } = string.Empty;
        public string? ProjectDescription { get; set; }
        public string? StatementOfNeedOrOpportunity { get; set; }
        public List<CorporateBusinessObjectiveDto> BusinessObjectives { get; set; } = new();
    }

    public class CorporateBusinessObjectiveDto
    {
        public string Objective { get; set; } = string.Empty;
        public string Alignment { get; set; } = string.Empty;
    }
}


