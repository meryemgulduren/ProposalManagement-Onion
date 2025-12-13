using SO.Application.DTOs.ProposalModule.UnplannedExpense;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SO.Application.Abstractions.Services.ProposalModule
{
    public interface IUnplannedExpenseService
    {
        Task<List<UnplannedExpenseDto>> GetUnplannedExpensesByProposalIdAsync(Guid proposalId);
        Task<UnplannedExpenseDto> CreateUnplannedExpenseAsync(UnplannedExpenseDto dto);
        Task<UnplannedExpenseDto> UpdateUnplannedExpenseAsync(UnplannedExpenseDto dto);
        Task<bool> DeleteUnplannedExpenseAsync(Guid id);
        Task<decimal> GetUnplannedExpensesTotalAsync(Guid proposalId);
    }
}
