using FinFlow_Domain.Entities;

namespace FinFlow_Domain.Interfaces
{
    public interface IIncomeRepository
    {
        Task AddAsync(Income income);

        Task<List<Income>> GetByUserIdAsync(Guid userId);

        Task<Income?> GetByIdAsync(Guid id);

        Task DeleteAsync(Income income);

        Task SaveChangesAsync();
    }
}