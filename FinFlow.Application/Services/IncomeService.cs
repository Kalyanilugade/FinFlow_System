using FinFlow.Application.DTOs.Income;
using FinFlow.Application.Interfaces;
using FinFlow_Domain.Entities;
using FinFlow_Domain.Interfaces;

namespace FinFlow.Application.Services
{
    public class IncomeService : IIncomeService
    {
        private readonly IIncomeRepository _incomeRepository;

        public IncomeService(IIncomeRepository incomeRepository)
        {
            _incomeRepository = incomeRepository;
        }

        public async Task AddIncomeAsync(Guid userId, IncomeDto dto)
        {
            var income = new Income
            {
                Id = Guid.NewGuid(),
                Amount = dto.Amount,
                Source = dto.Source,
                UserId = userId,
                Date = DateTime.UtcNow
            };

            await _incomeRepository.AddAsync(income);
            await _incomeRepository.SaveChangesAsync();
        }

        public async Task<List<Income>> GetUserIncomeAsync(Guid userId)
        {
            return await _incomeRepository.GetByUserIdAsync(userId);
        }

        public async Task DeleteIncomeAsync(Guid incomeId, Guid userId)
        {
            var income = await _incomeRepository.GetByIdAsync(incomeId);

            if (income == null || income.UserId != userId)
                throw new Exception("Income not found");

            await _incomeRepository.DeleteAsync(income);
            await _incomeRepository.SaveChangesAsync();
        }
    }
}