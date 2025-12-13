using SO.Application.DTOs.ProposalModule.Expense;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SO.Application.Abstractions.Services.ProposalModule
{
    public interface IExpenseService
    {
        Task<List<ExpenseDto>> GetExpensesByProposalIdAsync(Guid proposalId);
        Task<ExpenseDto> CreateExpenseAsync(ExpenseDto dto);
        Task<ExpenseDto> UpdateExpenseAsync(ExpenseDto dto);
        Task<bool> DeleteExpenseAsync(Guid id);
        Task<ExpenseSummaryDto> GetExpenseSummaryAsync(Guid proposalId);
    }
}

