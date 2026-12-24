using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Models;
using StyleSphere.Services;

namespace StyleSphere.Pages;

[EnableRateLimiting("login")]
public class RegisterModel(AppDbContext db, PasswordService passwords) : PageModel
{
    public User NewUser { get; private set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(
        string? name, string? email, string? phone, string? password, string? confirmPassword)
    {
        NewUser = new User { Name = name?.Trim() ?? "", Email = email?.Trim() ?? "", Phone = phone?.Trim() };
        var error = Checks.FirstError(NewUser) ?? PasswordService.Check(password)
            ?? (password == confirmPassword ? null : "Passwords do not match. Please try again.");
        if (error is not null) return Refuse(error);

        NewUser.Password = passwords.Hash(password!);
        db.Users.Add(NewUser);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException duplicate) when (duplicate.IsDuplicate())
        {
            return Refuse("Email already exists. Please use a different email or log in.");
        }

        HttpContext.SignIn(NewUser);
        TempData["SuccessMessage"] = "Your account is ready.";
        return RedirectToPage("/Index");
    }

    private PageResult Refuse(string reason)
    {
        ViewData["ErrorMessage"] = reason;
        return Page();
    }
}
