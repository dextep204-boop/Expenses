using System.ComponentModel.DataAnnotations;

namespace Expenses.Models;

public class Account
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Зазначте назву рахунку")]
    public string Name { get; set; } = "";
}