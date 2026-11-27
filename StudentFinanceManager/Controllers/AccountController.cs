using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudentFinanceManager.Models;
using StudentFinanceManager.ViewModels;

namespace StudentFinanceManager.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly SignInManager<ApplicationUser> _signIn;

    public AccountController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn)
    {
        _users = users;
        _signIn = signIn;
    }

    [HttpGet]
    public IActionResult Register() =>
        User.Identity?.IsAuthenticated == true ? RedirectToAction("Dashboard", "Home") : View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel m)
    {
        if (!ModelState.IsValid) return View(m);
        var user = new ApplicationUser { UserName = m.Email, Email = m.Email, FullName = m.FullName };
        var result = await _users.CreateAsync(user, m.Password);
        if (result.Succeeded)
        {
            await _signIn.SignInAsync(user, isPersistent: false);
            return RedirectToAction("Dashboard", "Home");
        }
        foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
        return View(m);
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Dashboard", "Home");
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel m, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(m);

        var result = await _signIn.PasswordSignInAsync(m.Email, m.Password, m.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded)
            return !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? Redirect(returnUrl)
                : RedirectToAction("Dashboard", "Home");

        ModelState.AddModelError("", result.IsLockedOut
            ? "Too many failed attempts. Try again in a few minutes."
            : "Invalid email or password.");
        return View(m);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signIn.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult ForgotPassword() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel m)
    {
        if (!ModelState.IsValid) return View(m);
        var user = await _users.FindByEmailAsync(m.Email);
        if (user != null)
        {
            var token = await _users.GeneratePasswordResetTokenAsync(user);
            // DEMO MODE: no email server, so the link is shown on the next page.
            // In production, email this link to the user instead.
            TempData["ResetLink"] = Url.Action("ResetPassword", "Account",
                new { email = m.Email, token }, Request.Scheme);
        }
        return RedirectToAction(nameof(ForgotPasswordConfirmation));
    }

    public IActionResult ForgotPasswordConfirmation() => View();

    [HttpGet]
    public IActionResult ResetPassword(string? token, string? email)
    {
        if (token == null || email == null) return BadRequest("Invalid password reset link.");
        return View(new ResetPasswordViewModel { Token = token, Email = email });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel m)
    {
        if (!ModelState.IsValid) return View(m);
        var user = await _users.FindByEmailAsync(m.Email);
        if (user == null) return RedirectToAction(nameof(ResetPasswordConfirmation));

        var result = await _users.ResetPasswordAsync(user, m.Token, m.Password);
        if (result.Succeeded) return RedirectToAction(nameof(ResetPasswordConfirmation));

        foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
        return View(m);
    }

    public IActionResult ResetPasswordConfirmation() => View();

    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var user = await _users.GetUserAsync(User);
        if (user == null) return RedirectToAction(nameof(Login));
        return View(new ProfileViewModel { FullName = user.FullName, Email = user.Email ?? "" });
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProfile(ProfileViewModel m)
    {
        var user = await _users.GetUserAsync(User);
        if (user == null) return RedirectToAction(nameof(Login));
        if (string.IsNullOrWhiteSpace(m.FullName))
            TempData["Error"] = "Name cannot be empty.";
        else
        {
            user.FullName = m.FullName.Trim();
            await _users.UpdateAsync(user);
            TempData["Msg"] = "Profile updated.";
        }
        return RedirectToAction(nameof(Profile));
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel m)
    {
        var user = await _users.GetUserAsync(User);
        if (user == null) return RedirectToAction(nameof(Login));
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Fill in all password fields and make sure the new passwords match.";
            return RedirectToAction(nameof(Profile));
        }
        var result = await _users.ChangePasswordAsync(user, m.CurrentPassword, m.NewPassword);
        if (result.Succeeded)
        {
            await _signIn.RefreshSignInAsync(user);
            TempData["Msg"] = "Password changed.";
        }
        else TempData["Error"] = string.Join(" ", result.Errors.Select(e => e.Description));
        return RedirectToAction(nameof(Profile));
    }
}