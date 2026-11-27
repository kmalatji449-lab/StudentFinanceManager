using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentFinanceManager.Data;
using StudentFinanceManager.Models;
using StudentFinanceManager.ViewModels;

namespace StudentFinanceManager.Controllers;

[Authorize]
public class BudgetsController : Controller
{
    private readonly AppDbContext _db;
    public BudgetsController(AppDbContext db) => _db = db;
    private string Uid => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var uid = Uid;
        var budgets = await _db.Budgets.Where(b => b.UserId == uid).ToListAsync();
        var txs = await _db.Transactions.Where(t => t.UserId == uid).ToListAsync();
        return View(BudgetStatus.Build(budgets, txs));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(string category, decimal monthlyLimit)
    {
        if (monthlyLimit <= 0 || !Transaction.ExpenseCategories.Contains(category))
        {
            TempData["Error"] = "Choose a category and enter a limit above 0.";
            return RedirectToAction(nameof(Index));
        }
        var uid = Uid;
        var b = await _db.Budgets.FirstOrDefaultAsync(x => x.UserId == uid && x.Category == category);
        if (b == null) _db.Budgets.Add(new Budget { UserId = uid, Category = category, MonthlyLimit = monthlyLimit });
        else b.MonthlyLimit = monthlyLimit;
        await _db.SaveChangesAsync();
        TempData["Msg"] = $"Budget for {category} saved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var uid = Uid;
        var b = await _db.Budgets.FirstOrDefaultAsync(x => x.Id == id && x.UserId == uid);
        if (b != null) { _db.Remove(b); await _db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}