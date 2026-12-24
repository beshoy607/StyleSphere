using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Services;

namespace StyleSphere.Pages.Admin.Users;

public class DeleteModel(AppDbContext db) : PageModel
{
    public string Name { get; private set; } = "";

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound();
        Name = user.Name;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (id == HttpContext.CurrentUserId())
        {
            TempData["ErrorMessage"] = "You cannot delete your own account.";
            return RedirectToPage("Index");
        }

        try
        {
            await db.Users.Where(u => u.UserID == id).ExecuteDeleteAsync();
            TempData["SuccessMessage"] = "The user was deleted.";
        }
        catch (SqlException error) when (error.IsStillInUse())
        {
            TempData["ErrorMessage"] = "This user has orders or reviews, so the account has to stay.";
        }

        return RedirectToPage("Index");
    }
}
