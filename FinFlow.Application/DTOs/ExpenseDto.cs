namespace FinFlow.Application.DTOs.Expense
{
    public class ExpenseDto
    {
        public decimal Amount { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;
    }
}