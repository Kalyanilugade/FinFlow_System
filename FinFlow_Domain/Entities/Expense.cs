namespace FinFlow.Domain.Entities
{
    public class Expense
    {
        public Guid Id { get; set; }

        public decimal Amount { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        public Guid UserId { get; set; }
    }
}
