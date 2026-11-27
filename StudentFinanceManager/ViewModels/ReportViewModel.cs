namespace StudentFinanceManager.ViewModels;

public class MonthRow
{
    public string Label { get; set; } = "";
    public decimal Income { get; set; }
    public decimal Expense { get; set; }
}

public class ReportViewModel
{
    public List<MonthRow> Months { get; set; } = new();
    public decimal Max { get; set; }
    public decimal TotalIncome { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal SavingsRate { get; set; }
    public List<KeyValuePair<string, decimal>> TopCategories { get; set; } = new();
}