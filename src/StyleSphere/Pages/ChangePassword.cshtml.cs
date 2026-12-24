using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Services;

namespace StyleSphere.Pages;

[EnableRateLimiting("login")]
public class ChangePasswordModel(AppDbContext db, PasswordService passwords) : PageModel
{
    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(string? oldPassword, string? newPassword, string? confirmPassword)
    {
        var userId = HttpContext.CurrentUserId();
        var user = await db.Users.SingleAsync(u => u.UserID == userId);
        var error = PasswordService.Check(newPassword)
            ?? (newPassword == confirmPassword ? null : "New password and confirmation do not match.")
            ?? (passwords.Matches(user, oldPassword ?? "") ? null : "Current password is incorrect. Please try again.");
        if (error is not null)
        {
            ViewData["ErrorMessage"] = error;
            return Page();
        }

        user.Password = passwords.Hash(newPassword!);
        await db.SaveChangesAsync();
        TempData["SuccessMessage"] = "Password changed successfully.";
        return RedirectToPage();
    }
}
