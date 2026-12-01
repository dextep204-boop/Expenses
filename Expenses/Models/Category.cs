using System.ComponentModel.DataAnnotations;

namespace Expenses.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Зазначте назву категорії")]
    public string Name { get; set; } = "";
}