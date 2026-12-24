using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Models;
using StyleSphere.Services;

namespace StyleSphere.Pages;

[EnableRateLimiting("login")]
public class loginModel(AppDbContext db, PasswordService passwords) : PageModel
{
    [BindProperty(SupportsGet = true)] public string? ReturnUrl { get; set; }
    public string? Email { get; private set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(string? email, string? password)
    {
        Email = email?.Trim();
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == Email);
        if (!passwords.Matches(user, password ?? ""))
        {
            ViewData["ErrorMessage"] = "Invalid email or password. Please try again.";
            return Page();
        }

        HttpContext.SignIn(user!);
        // Url.IsLocalUrl stops a crafted link from sending people to another site after login.
        if (Url.IsLocalUrl(ReturnUrl)) return LocalRedirect(ReturnUrl);
        return RedirectToPage(user!.Role == Roles.Admin ? "/Admin/Index" : "/Index");
    }
}
