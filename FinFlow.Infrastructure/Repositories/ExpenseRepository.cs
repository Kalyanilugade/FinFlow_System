using FinFlow.Domain.Entities;
using FinFlow.Domain.Interfaces;
using FinFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FinFlow.Infrastructure.Repositories
{
    public class ExpenseRepository
        : IExpenseRepository
    {
        private readonly AppDbContext _context;

        public ExpenseRepository(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(
            Expense expense)
        {
            await _context.Expenses
                .AddAsync(expense);
        }

        public async Task<List<Expense>>
            GetByUserIdAsync(Guid userId)
        {
            return await _context.Expenses
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task<Expense?>
            GetByIdAsync(Guid id)
        {
            return await _context.Expenses
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public Task DeleteAsync(
            Expense expense)
        {
            _context.Expenses.Remove(expense);

            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}