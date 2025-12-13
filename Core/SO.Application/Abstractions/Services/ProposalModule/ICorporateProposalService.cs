using System;
using System.Threading.Tasks;
using SO.Application.DTOs.ProposalModule.Corporate;

namespace SO.Application.Abstractions.Services.ProposalModule
{
    public interface ICorporateProposalService
    {
        Task<string> UpsertProjectSummaryAsync(CorporateProposalSummaryDto dto);
        Task<CorporateProposalSummaryDto?> GetProjectSummaryAsync(string proposalId);
        Task UpsertInitiatorSponsorAsync(CorporateInitiatorSponsorDto dto);
        Task<CorporateInitiatorSponsorDto?> GetInitiatorSponsorAsync(string proposalId);
        Task UpsertCustomersAndDeliverablesAsync(CorporateCustomersDeliverablesDto dto);
        Task<CorporateCustomersDeliverablesDto?> GetCustomersAndDeliverablesAsync(string proposalId);
        Task UpsertProjectApproachAsync(CorporateProjectApproachDto dto);
        Task<CorporateProjectApproachDto?> GetProjectApproachAsync(string proposalId);
        Task UpsertResourceRequirementsAsync(CorporateResourceRequirementsDto dto);
        Task<CorporateResourceRequirementsDto?> GetResourceRequirementsAsync(string proposalId);
        Task UpsertSuccessCriteriaAsync(CorporateSuccessCriteriaDto dto);
        Task<CorporateSuccessCriteriaDto?> GetSuccessCriteriaAsync(string proposalId);
        Task UpsertCriticalSuccessFactorsAsync(CorporateCriticalSuccessFactorsDto dto);
        Task<CorporateCriticalSuccessFactorsDto?> GetCriticalSuccessFactorsAsync(string proposalId);
    }
}


