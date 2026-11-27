using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentFinanceManager.Data;
using StudentFinanceManager.Models;

namespace StudentFinanceManager.Controllers;

[Authorize]
public class TransactionsController : Controller
{
    private readonly AppDbContext _db;
    public TransactionsController(AppDbContext db) => _db = db;
    private string Uid => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index(string? category)
    {
        var uid = Uid;
        var all = await _db.Transactions.Where(t => t.UserId == uid).ToListAsync();
        var q = all.AsEnumerable();
        if (!string.IsNullOrEmpty(category)) q = q.Where(t => t.Category == category);
        ViewBag.Category = category;
        return View(q.OrderByDescending(t => t.Date).ThenByDescending(t => t.Id).ToList());
    }

    public IActionResult Create() => View(new Transaction());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Transaction t)
    {
        if (!ModelState.IsValid) return View(t);
        t.Id = 0;
        t.UserId = Uid;
        _db.Add(t);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var uid = Uid;
        var t = await _db.Transactions.FirstOrDefaultAsync(x => x.Id == id && x.UserId == uid);
        return t == null ? NotFound() : View(t);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Transaction t)
    {
        if (id != t.Id) return BadRequest();
        var uid = Uid;
        var existing = await _db.Transactions.FirstOrDefaultAsync(x => x.Id == id && x.UserId == uid);
        if (existing == null) return NotFound();
        if (!ModelState.IsValid) return View(t);

        existing.Description = t.Description;
        existing.Amount = t.Amount;
        existing.Type = t.Type;
        existing.Category = t.Category;
        existing.Date = t.Date;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var uid = Uid;
        var t = await _db.Transactions.FirstOrDefaultAsync(x => x.Id == id && x.UserId == uid);
        if (t != null) { _db.Remove(t); await _db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}