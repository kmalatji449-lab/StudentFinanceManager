using System.ComponentModel.DataAnnotations;

namespace StudentFinanceManager.Models;

public class Budget
{
    public int Id { get; set; }
    public string? UserId { get; set; }

    [Required]
    public string Category { get; set; } = "";

    [Range(1, 100000000)]
    public decimal MonthlyLimit { get; set; }
}