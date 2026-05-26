namespace FinFlow.Application.DTOs.Dashboard
{
    public class DashboardDto
    {
        public decimal TotalIncome { get; set; }

        public decimal TotalExpense { get; set; }

        public decimal Balance { get; set; }

        public List<object> RecentTransactions
        { get; set; } = [];
    }
}