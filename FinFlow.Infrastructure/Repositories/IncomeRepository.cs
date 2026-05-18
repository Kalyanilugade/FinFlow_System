using FinFlow_Domain.Entities;
using FinFlow_Domain.Interfaces;
using FinFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FinFlow.Infrastructure.Repositories
{
    public class IncomeRepository : IIncomeRepository
    {
        private readonly AppDbContext _context;

        public IncomeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Income income)
        {
            await _context.Incomes.AddAsync(income);
        }

        public async Task<List<Income>> GetByUserIdAsync(Guid userId)
        {
            return await _context.Incomes
                .Where(x => x.UserId == userId)
                .ToListAsync();
        }

        public async Task<Income?> GetByIdAsync(Guid id)
        {
            return await _context.Incomes
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task DeleteAsync(Income income)
        {
            _context.Incomes.Remove(income);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}