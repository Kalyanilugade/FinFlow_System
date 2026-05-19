using FinFlow.Application.DTOs.Expense;

namespace FinFlow.Application.Interfaces
{
    public interface IExpenseService
    {
        Task AddExpenseAsync(
            Guid userId,
            ExpenseDto dto);

        Task<List<object>> GetUserExpenseAsync(
            Guid userId);

        Task DeleteExpenseAsync(
            Guid expenseId,
            Guid userId);
    }
}