using Microsoft.EntityFrameworkCore;
using SO.Application.Abstractions.Services.ProposalModule;
using SO.Application.DTOs.ProposalModule.SubcontractorExpense;
using SO.Application.Repositories;
using SO.Domain.Entities.ProposalModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SO.Persistence.Services.ProposalModule
{
    public class SubcontractorExpenseService : ISubcontractorExpenseService
    {
        private readonly IWriteRepository<SubcontractorExpense> _writeRepository;
        private readonly IReadRepository<SubcontractorExpense> _readRepository;

        public SubcontractorExpenseService(
            IWriteRepository<SubcontractorExpense> writeRepository,
            IReadRepository<SubcontractorExpense> readRepository)
        {
            _writeRepository = writeRepository;
            _readRepository = readRepository;
        }

        public async Task<List<SubcontractorExpenseDto>> GetSubcontractorExpensesByProposalIdAsync(Guid proposalId)
        {
            return await _readRepository.Table
                .Where(e => e.ProposalId == proposalId && !e.IsDeleted)
                .Select(e => new SubcontractorExpenseDto
                {
                    Id = e.Id,
                    ProposalId = e.ProposalId,
                    Category = e.Category,
                    Type = e.Type,
                    Description = e.Description,
                           Quantity = e.Quantity,
                           UnitPrice = e.UnitPrice,
                           TotalPrice = e.TotalPrice,
                           Notes = e.Notes
                })
                .ToListAsync();
        }

        public async Task<SubcontractorExpenseDto> CreateSubcontractorExpenseAsync(SubcontractorExpenseDto dto)
        {
            var expense = new SubcontractorExpense
            {
                Id = Guid.NewGuid(),
                ProposalId = dto.ProposalId,
                Category = dto.Category,
                Type = dto.Type,
                Description = dto.Description,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                TotalPrice = dto.TotalPrice,
                Notes = dto.Notes,
                CreatedDate = DateTime.UtcNow,
                ModifiedDate = DateTime.UtcNow
            };

            await _writeRepository.AddAsync(expense);
            await _writeRepository.SaveAsync();

            dto.Id = expense.Id;
            return dto;
        }

        public async Task<SubcontractorExpenseDto> UpdateSubcontractorExpenseAsync(SubcontractorExpenseDto dto)
        {
            var expense = await _writeRepository.Table.FirstOrDefaultAsync(e => e.Id == dto.Id);
            if (expense == null) throw new Exception("Subcontractor expense not found");

            expense.Category = dto.Category;
            expense.Type = dto.Type;
            expense.Description = dto.Description;
            expense.Quantity = dto.Quantity;
            expense.UnitPrice = dto.UnitPrice;
            expense.TotalPrice = dto.TotalPrice;
            expense.Notes = dto.Notes;
            expense.ModifiedDate = DateTime.UtcNow;

            _writeRepository.Update(expense);
            await _writeRepository.SaveAsync();

            return dto;
        }

        public async Task<bool> DeleteSubcontractorExpenseAsync(Guid id)
        {
            var expense = await _writeRepository.Table.FirstOrDefaultAsync(e => e.Id == id);
            if (expense == null) return false;

            expense.IsDeleted = true;
            expense.ModifiedDate = DateTime.UtcNow;

            _writeRepository.Update(expense);
            await _writeRepository.SaveAsync();
            return true;
        }

        public async Task<decimal> GetSubcontractorExpensesTotalAsync(Guid proposalId)
        {
            return await _readRepository.Table
                .Where(e => e.ProposalId == proposalId && !e.IsDeleted)
                .SumAsync(e => e.TotalPrice ?? 0);
        }
    }
}

