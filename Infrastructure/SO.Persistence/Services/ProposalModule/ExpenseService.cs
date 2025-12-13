using Microsoft.EntityFrameworkCore;
using SO.Application.Abstractions.Services.ProposalModule;
using SO.Application.DTOs.ProposalModule.Expense;
using SO.Application.Repositories;
using SO.Domain.Entities.ProposalModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SO.Persistence.Services.ProposalModule
{
    public class ExpenseService : IExpenseService
    {
        private readonly IWriteRepository<Expense> _writeRepository;
        private readonly IReadRepository<Expense> _readRepository;

        public ExpenseService(
            IWriteRepository<Expense> writeRepository,
            IReadRepository<Expense> readRepository)
        {
            _writeRepository = writeRepository;
            _readRepository = readRepository;
        }

        public async Task<List<ExpenseDto>> GetExpensesByProposalIdAsync(Guid proposalId)
        {
            var expenses = await _readRepository.Table
                .Where(e => e.ProposalId == proposalId && !e.IsDeleted)
                .OrderBy(e => e.Category)
                .ThenBy(e => e.CreatedDate)
                .Select(e => new ExpenseDto
                {
                    Id = e.Id,
                    ProposalId = e.ProposalId,
                    Category = e.Category,
                    Type = e.Type,
                    Description = e.Description,
                    UnitPrice = e.UnitPrice,
                    TotalPrice = e.TotalPrice,
                    CurrencyType = e.CurrencyType,
                    Notes = e.Notes
                })
                .ToListAsync();

            return expenses;
        }

        public async Task<ExpenseDto> CreateExpenseAsync(ExpenseDto dto)
        {
            var expense = new Expense
            {
                Id = Guid.NewGuid(),
                ProposalId = dto.ProposalId,
                Category = dto.Category,
                Type = dto.Type,
                Description = dto.Description,
                UnitPrice = dto.UnitPrice,
                TotalPrice = dto.TotalPrice,
                CurrencyType = dto.CurrencyType,
                Notes = dto.Notes,
                CreatedDate = DateTime.UtcNow,
                ModifiedDate = DateTime.UtcNow
            };

            await _writeRepository.AddAsync(expense);
            await _writeRepository.SaveAsync();

            dto.Id = expense.Id;
            return dto;
        }

        public async Task<ExpenseDto> UpdateExpenseAsync(ExpenseDto dto)
        {
            var expense = await _writeRepository.Table
                .FirstOrDefaultAsync(e => e.Id == dto.Id);

            if (expense == null)
                throw new Exception("Expense not found");

            expense.Category = dto.Category;
            expense.Type = dto.Type;
            expense.Description = dto.Description;
            expense.UnitPrice = dto.UnitPrice;
            expense.TotalPrice = dto.TotalPrice;
            expense.CurrencyType = dto.CurrencyType;
            expense.Notes = dto.Notes;
            expense.ModifiedDate = DateTime.UtcNow;

            _writeRepository.Update(expense);
            await _writeRepository.SaveAsync();

            return dto;
        }

        public async Task<bool> DeleteExpenseAsync(Guid id)
        {
            var expense = await _writeRepository.Table
                .FirstOrDefaultAsync(e => e.Id == id);

            if (expense == null)
                return false;

            expense.IsDeleted = true;
            expense.ModifiedDate = DateTime.UtcNow;

            _writeRepository.Update(expense);
            await _writeRepository.SaveAsync();

            return true;
        }

        public async Task<ExpenseSummaryDto> GetExpenseSummaryAsync(Guid proposalId)
        {
            var expenses = await _readRepository.Table
                .Where(e => e.ProposalId == proposalId && !e.IsDeleted)
                .ToListAsync();

            var summary = new ExpenseSummaryDto
            {
                TotalTL = expenses.Where(e => e.CurrencyType == "TL").Sum(e => e.TotalPrice ?? 0),
                TotalUSD = expenses.Where(e => e.CurrencyType == "USD").Sum(e => e.TotalPrice ?? 0),
                TotalEUR = expenses.Where(e => e.CurrencyType == "EUR").Sum(e => e.TotalPrice ?? 0)
            };

            return summary;
        }
    }
}

