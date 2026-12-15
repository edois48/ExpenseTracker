namespace ExpenseTracker;

public sealed class Expense
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public string Type { get; set; } = "Gider";
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
}
