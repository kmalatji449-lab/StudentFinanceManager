using System.ComponentModel.DataAnnotations;

namespace StudentFinanceManager.Models;

public enum TransactionType { Income, Expense }

public class Transaction
{
    public int Id { get; set; }
    public string? UserId { get; set; }

    [Required, StringLength(100)]
    public string Description { get; set; } = "";

    [Range(0.01, 1000000, ErrorMessage = "Enter an amount greater than 0")]
    public decimal Amount { get; set; }

    public TransactionType Type { get; set; }

    [Required]
    public string Category { get; set; } = "Other";

    [DataType(DataType.Date)]
    public DateTime Date { get; set; } = DateTime.Today;

    public static readonly string[] Categories =
        { "Allowance", "Salary", "Food", "Rent", "Transport", "Tuition", "Books", "Entertainment", "Other" };

    public static readonly string[] ExpenseCategories =
        { "Food", "Rent", "Transport", "Tuition", "Books", "Entertainment", "Other" };
}