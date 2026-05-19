using FinFlow.Application.DTOs.Expense;
using FinFlow.Application.Interfaces;
using FinFlow.Domain.Entities;
using FinFlow.Domain.Interfaces;

namespace FinFlow.Application.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly IExpenseRepository _expenseRepository;

        public ExpenseService(
            IExpenseRepository expenseRepository)
        {
            _expenseRepository = expenseRepository;
        }

        public async Task AddExpenseAsync(
            Guid userId,
            ExpenseDto dto)
        {
            var expense = new Expense
            {
                Id = Guid.NewGuid(),

                Amount = dto.Amount,

                Title = dto.Title,

                Category = dto.Category,

                UserId = userId
            };

            await _expenseRepository.AddAsync(expense);

            await _expenseRepository.SaveChangesAsync();
        }

        public async Task<List<object>> GetUserExpenseAsync(
            Guid userId)
        {
            var expenses =
                await _expenseRepository
                .GetByUserIdAsync(userId);

            return expenses.Select(x => new
            {
                x.Id,

                x.Amount,

                x.Title,

                x.Category,

                x.CreatedAt
            }).Cast<object>().ToList();
        }

        public async Task DeleteExpenseAsync(
            Guid expenseId,
            Guid userId)
        {
            var expense =
                await _expenseRepository
                .GetByIdAsync(expenseId);

            if (expense == null)
            {
                throw new Exception("Expense not found");
            }

            if (expense.UserId != userId)
            {
                throw new Exception("Unauthorized");
            }

            await _expenseRepository.DeleteAsync(expense);

            await _expenseRepository.SaveChangesAsync();
        }
    }
}