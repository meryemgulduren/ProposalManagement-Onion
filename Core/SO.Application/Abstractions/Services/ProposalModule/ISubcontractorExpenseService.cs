using SO.Application.DTOs.ProposalModule.SubcontractorExpense;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SO.Application.Abstractions.Services.ProposalModule
{
    public interface ISubcontractorExpenseService
    {
        Task<List<SubcontractorExpenseDto>> GetSubcontractorExpensesByProposalIdAsync(Guid proposalId);
        Task<SubcontractorExpenseDto> CreateSubcontractorExpenseAsync(SubcontractorExpenseDto dto);
        Task<SubcontractorExpenseDto> UpdateSubcontractorExpenseAsync(SubcontractorExpenseDto dto);
        Task<bool> DeleteSubcontractorExpenseAsync(Guid id);
        Task<decimal> GetSubcontractorExpensesTotalAsync(Guid proposalId);
    }
}

