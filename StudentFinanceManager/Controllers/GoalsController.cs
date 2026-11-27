using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentFinanceManager.Data;
using StudentFinanceManager.Models;

namespace StudentFinanceManager.Controllers;

[Authorize]
public class GoalsController : Controller
{
    private readonly AppDbContext _db;
    public GoalsController(AppDbContext db) => _db = db;
    private string Uid => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var uid = Uid;
        return View(await _db.SavingsGoals.Where(g => g.UserId == uid).ToListAsync());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SavingsGoal g)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Enter a goal name and a target amount above 0.";
            return RedirectToAction(nameof(Index));
        }
        g.Id = 0;
        g.UserId = Uid;
        g.SavedAmount = 0;
        _db.Add(g);
        await _db.SaveChangesAsync();
        TempData["Msg"] = "Goal created. Good luck!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddFunds(int id, decimal amount)
    {
        var uid = Uid;
        var g = await _db.SavingsGoals.FirstOrDefaultAsync(x => x.Id == id && x.UserId == uid);
        if (g == null) return NotFound();
        if (amount <= 0) TempData["Error"] = "Enter an amount above 0.";
        else
        {
            g.SavedAmount += amount;
            await _db.SaveChangesAsync();
            TempData["Msg"] = g.SavedAmount >= g.TargetAmount ? $"🎉 You reached your goal: {g.Name}!" : "Funds added.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var uid = Uid;
        var g = await _db.SavingsGoals.FirstOrDefaultAsync(x => x.Id == id && x.UserId == uid);
        if (g != null) { _db.Remove(g); await _db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}