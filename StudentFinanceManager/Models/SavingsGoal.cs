using System.ComponentModel.DataAnnotations;

namespace StudentFinanceManager.Models;

public class SavingsGoal
{
    public int Id { get; set; }
    public string? UserId { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = "";

    [Range(1, 100000000)]
    public decimal TargetAmount { get; set; }

    public decimal SavedAmount { get; set; }

    [DataType(DataType.Date)]
    public DateTime? TargetDate { get; set; }

    public int Percent => TargetAmount == 0 ? 0 : (int)Math.Min(100, SavedAmount / TargetAmount * 100);
}