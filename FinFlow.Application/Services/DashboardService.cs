using FinFlow.Application.DTOs.Dashboard;
using FinFlow.Application.Interfaces;

using FinFlow.Domain.Interfaces;
using FinFlow_Domain.Interfaces;

namespace FinFlow.Application.Services
{
    public class DashboardService
        : IDashboardService
    {
        private readonly IIncomeRepository
            _incomeRepository;

        private readonly IExpenseRepository
            _expenseRepository;

        public DashboardService(
            IIncomeRepository incomeRepository,
            IExpenseRepository expenseRepository)
        {
            _incomeRepository =
                incomeRepository;

            _expenseRepository =
                expenseRepository;
        }

        public async Task<DashboardDto>
     GetDashboardAsync(Guid userId)
        {
            var incomes =
                await _incomeRepository
                .GetByUserIdAsync(userId);

            var expenses =
                await _expenseRepository
                .GetByUserIdAsync(userId);

            var totalIncome =
                incomes.Sum(x => x.Amount);

            var totalExpense =
                expenses.Sum(x => x.Amount);

            var recentIncome =
                incomes.Select(x => new
                {
                    Type = "Income",

                    Name = x.Source,

                    x.Amount,

                    TransactionDate = x.Date
                });

            var recentExpense =
                expenses.Select(x => new
                {
                    Type = "Expense",

                    Name = x.Title,

                    x.Amount,

                    TransactionDate = x.CreatedAt
                });

            var recentTransactions =
                recentIncome
                .Cast<dynamic>()
                .Concat(recentExpense.Cast<dynamic>())
                .OrderByDescending(x =>
                    x.TransactionDate)
                .Take(5)
                .ToList<object>();

            return new DashboardDto
            {
                TotalIncome = totalIncome,

                TotalExpense = totalExpense,

                Balance =
                    totalIncome - totalExpense,

                RecentTransactions =
                    recentTransactions
            };
        }
    }
}