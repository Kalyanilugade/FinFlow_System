using FinFlow.Application.DTOs.Income;
using FinFlow_Domain.Entities;

namespace FinFlow.Application.Interfaces
{
    public interface IIncomeService
    {
        Task AddIncomeAsync(Guid userId, IncomeDto dto);

        Task<List<Income>> GetUserIncomeAsync(Guid userId);

        Task DeleteIncomeAsync(Guid incomeId, Guid userId);
    }
}