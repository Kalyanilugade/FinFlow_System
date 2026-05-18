namespace FinFlow_Domain.Entities
{
    public class Income
    {
        public Guid Id { get; set; }

        public decimal Amount { get; set; }

        public string Source { get; set; } = string.Empty;
        // Salary, Freelance, Bonus

        public DateTime Date { get; set; } = DateTime.UtcNow;

        public Guid UserId { get; set; }
    }
}