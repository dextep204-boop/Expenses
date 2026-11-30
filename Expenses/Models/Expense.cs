namespace Expenses.Models;

public class Expense
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public decimal Amount { get; set; }
    public decimal PlannedAmount { get; set; }
    public DateOnly SpentOn { get; set; }
    public string? Comment { get; set; }
    public bool IsNecessary { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
}