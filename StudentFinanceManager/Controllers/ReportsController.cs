using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentFinanceManager.Data;
using StudentFinanceManager.Models;
using StudentFinanceManager.ViewModels;

namespace StudentFinanceManager.Controllers;

[Authorize]
public class ReportsController : Controller
{
    private readonly AppDbContext _db;
    public ReportsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var uid = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var all = await _db.Transactions.Where(t => t.UserId == uid).ToListAsync();

        var first = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-5);
        var months = Enumerable.Range(0, 6).Select(i => first.AddMonths(i)).Select(m => new MonthRow
        {
            Label = m.ToString("MMM yy"),
            Income = all.Where(t => t.Type == TransactionType.Income && t.Date.Year == m.Year && t.Date.Month == m.Month).Sum(t => t.Amount),
            Expense = all.Where(t => t.Type == TransactionType.Expense && t.Date.Year == m.Year && t.Date.Month == m.Month).Sum(t => t.Amount)
        }).ToList();

        var income = months.Sum(m => m.Income);
        var expenses = months.Sum(m => m.Expense);

        return View(new ReportViewModel
        {
            Months = months,
            Max = months.Max(m => Math.Max(m.Income, m.Expense)),
            TotalIncome = income,
            TotalExpenses = expenses,
            SavingsRate = income == 0 ? 0 : Math.Round((income - expenses) / income * 100, 1),
            TopCategories = all.Where(t => t.Type == TransactionType.Expense && t.Date >= first)
                .GroupBy(t => t.Category)
                .Select(g => new KeyValuePair<string, decimal>(g.Key, g.Sum(t => t.Amount)))
                .OrderByDescending(x => x.Value).Take(5).ToList()
        });
    }
}