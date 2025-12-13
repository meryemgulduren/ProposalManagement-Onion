using Microsoft.EntityFrameworkCore;
using SO.Application.Abstractions.Services.ProposalModule;
using SO.Application.DTOs.ProposalModule.UnplannedExpense;
using SO.Application.Repositories;
using SO.Domain.Entities.ProposalModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SO.Persistence.Services.ProposalModule
{
    public class UnplannedExpenseService : IUnplannedExpenseService
    {
        private readonly IWriteRepository<UnplannedExpense> _writeRepository;
        private readonly IReadRepository<UnplannedExpense> _readRepository;

        public UnplannedExpenseService(
            IWriteRepository<UnplannedExpense> writeRepository,
            IReadRepository<UnplannedExpense> readRepository)
        {
            _writeRepository = writeRepository;
            _readRepository = readRepository;
        }

        public async Task<List<UnplannedExpenseDto>> GetUnplannedExpensesByProposalIdAsync(Guid proposalId)
        {
            return await _readRepository.Table
                .Where(e => e.ProposalId == proposalId && !e.IsDeleted)
                .Select(e => new UnplannedExpenseDto
                {
                    Id = e.Id,
                    ProposalId = e.ProposalId,
                    ExpenseType = e.ExpenseType,
                    Description = e.Description,
                    PlannedCost = e.PlannedCost,
                    PlannedCurrency = e.PlannedCurrency,
                    ActualCost = e.ActualCost,
                    ActualCurrency = e.ActualCurrency,
                    Reason = e.Reason,
                    ExpenseDate = e.ExpenseDate,
                    RequestedBy = e.RequestedBy
                })
                .ToListAsync();
        }

        public async Task<UnplannedExpenseDto> CreateUnplannedExpenseAsync(UnplannedExpenseDto dto)
        {
            var expense = new UnplannedExpense
            {
                Id = Guid.NewGuid(),
                ProposalId = dto.ProposalId,
                ExpenseType = dto.ExpenseType,
                Description = dto.Description,
                PlannedCost = dto.PlannedCost,
                PlannedCurrency = dto.PlannedCurrency,
                ActualCost = dto.ActualCost,
                ActualCurrency = dto.ActualCurrency,
                Reason = dto.Reason,
                ExpenseDate = dto.ExpenseDate,
                RequestedBy = dto.RequestedBy,
                CreatedDate = DateTime.UtcNow,
                ModifiedDate = DateTime.UtcNow
            };

            await _writeRepository.AddAsync(expense);
            await _writeRepository.SaveAsync();

            dto.Id = expense.Id;
            return dto;
        }

        public async Task<UnplannedExpenseDto> UpdateUnplannedExpenseAsync(UnplannedExpenseDto dto)
        {
            var expense = await _writeRepository.Table.FirstOrDefaultAsync(e => e.Id == dto.Id);
            if (expense == null) throw new Exception("Unplanned expense not found");

            expense.ExpenseType = dto.ExpenseType;
            expense.Description = dto.Description;
            expense.PlannedCost = dto.PlannedCost;
            expense.PlannedCurrency = dto.PlannedCurrency;
            expense.ActualCost = dto.ActualCost;
            expense.ActualCurrency = dto.ActualCurrency;
            expense.Reason = dto.Reason;
            expense.ExpenseDate = dto.ExpenseDate;
            expense.RequestedBy = dto.RequestedBy;
            expense.ModifiedDate = DateTime.UtcNow;

            _writeRepository.Update(expense);
            await _writeRepository.SaveAsync();

            return dto;
        }

        public async Task<bool> DeleteUnplannedExpenseAsync(Guid id)
        {
            var expense = await _writeRepository.Table.FirstOrDefaultAsync(e => e.Id == id);
            if (expense == null) return false;

            expense.IsDeleted = true;
            expense.ModifiedDate = DateTime.UtcNow;

            _writeRepository.Update(expense);
            await _writeRepository.SaveAsync();
            return true;
        }

        public async Task<decimal> GetUnplannedExpensesTotalAsync(Guid proposalId)
        {
            return await _readRepository.Table
                .Where(e => e.ProposalId == proposalId && !e.IsDeleted)
                .SumAsync(e => e.ActualCost ?? 0);
        }
    }
}
