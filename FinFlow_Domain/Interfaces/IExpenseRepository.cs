using FinFlow.Domain.Entities;

namespace FinFlow.Domain.Interfaces
{
    public interface IExpenseRepository
    {
        Task AddAsync(Expense expense);

        Task<List<Expense>> GetByUserIdAsync(Guid userId);

        Task<Expense?> GetByIdAsync(Guid id);

        Task DeleteAsync(Expense expense);

        Task SaveChangesAsync();
    }
}