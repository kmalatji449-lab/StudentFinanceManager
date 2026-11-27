using StudentFinanceManager.Models;

namespace StudentFinanceManager.ViewModels;

public class DashboardViewModel
{
    public string Name { get; set; } = "";
    public decimal TotalIncome { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal Balance => TotalIncome - TotalExpenses;
    public List<KeyValuePair<string, decimal>> ExpensesByCategory { get; set; } = new();
    public List<Transaction> Recent { get; set; } = new();
    public List<BudgetStatus> Budgets { get; set; } = new();
    public List<SavingsGoal> Goals { get; set; } = new();
}

public class BudgetStatus
{
    public Budget Budget { get; set; } = null!;
    public decimal Spent { get; set; }
    public bool Over => Spent > Budget.MonthlyLimit;
    public decimal Percent => Budget.MonthlyLimit == 0 ? 0 : Math.Min(100, Spent / Budget.MonthlyLimit * 100);

    public static List<BudgetStatus> Build(IEnumerable<Budget> budgets, IEnumerable<Transaction> txs)
    {
        var start = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var spent = txs.Where(t => t.Type == TransactionType.Expense && t.Date >= start)
                       .GroupBy(t => t.Category)
                       .ToDictionary(g => g.Key, g => g.Sum(t => t.Amount));
        return budgets.Select(b => new BudgetStatus { Budget = b, Spent = spent.GetValueOrDefault(b.Category) })
                      .OrderByDescending(s => s.Percent).ToList();
    }
}