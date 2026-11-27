using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentFinanceManager.Data;
using StudentFinanceManager.Models;
using StudentFinanceManager.ViewModels;

namespace StudentFinanceManager.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _users;

    public HomeController(AppDbContext db, UserManager<ApplicationUser> users)
    {
        _db = db;
        _users = users;
    }

    public IActionResult Index() =>
        User.Identity?.IsAuthenticated == true ? RedirectToAction(nameof(Dashboard)) : View();

    [Authorize]
    public async Task<IActionResult> Dashboard()
    {
        var uid = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var all = await _db.Transactions.Where(t => t.UserId == uid).ToListAsync();
        var budgets = await _db.Budgets.Where(b => b.UserId == uid).ToListAsync();
        var goals = (await _db.SavingsGoals.Where(g => g.UserId == uid).ToListAsync()).Take(3).ToList();
        var user = await _users.GetUserAsync(User);

        var vm = new DashboardViewModel
        {
            Name = (user?.FullName ?? "").Split(' ')[0],
            TotalIncome = all.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount),
            TotalExpenses = all.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount),
            ExpensesByCategory = all.Where(t => t.Type == TransactionType.Expense)
                .GroupBy(t => t.Category)
                .Select(g => new KeyValuePair<string, decimal>(g.Key, g.Sum(t => t.Amount)))
                .OrderByDescending(x => x.Value).ToList(),
            Recent = all.OrderByDescending(t => t.Date).ThenByDescending(t => t.Id).Take(5).ToList(),
            Budgets = BudgetStatus.Build(budgets, all).Take(3).ToList(),
            Goals = goals
        };
        return View(vm);
    }

    public IActionResult About() => View();
    public IActionResult Tips() => View();
    public IActionResult Error() => Content("Something went wrong.");
}