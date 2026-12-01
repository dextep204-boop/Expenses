using System.ComponentModel.DataAnnotations;

namespace Expenses.Models;

public class Expense
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Зазначте назву витрати")]
    [StringLength(100, ErrorMessage = "Назва має містити не більше 100 символів")]
    public string Title { get; set; } = "";

    [Range(0.01, 1000000, ErrorMessage = "Введіть суму від 0,01 до 1 000 000 грн")]
    public decimal Amount { get; set; }

    [Range(0, 1000000, ErrorMessage = "Запланована сума має бути від 0 до 1 000 000 грн")]
    public decimal PlannedAmount { get; set; }

    public DateOnly SpentOn { get; set; } =
        DateOnly.FromDateTime(DateTime.Today);

    [StringLength(500, ErrorMessage = "Коментар має містити не більше 500 символів")]
    public string? Comment { get; set; }

    public bool IsNecessary { get; set; }

    public PaymentMethod PaymentMethod { get; set; }
    public int CategoryId { get; set; }
public Category? Category { get; set; }

public int AccountId { get; set; }
public Account? Account { get; set; }
}