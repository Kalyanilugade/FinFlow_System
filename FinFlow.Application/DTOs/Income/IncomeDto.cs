namespace FinFlow.Application.DTOs.Income
{
    public class IncomeDto
    {
        public decimal Amount { get; set; }

        public string Source { get; set; } = string.Empty;
    }
}