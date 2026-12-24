using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Services;

namespace StyleSphere.Pages.Admin.Categories;

public class DeleteModel(AppDbContext db) : PageModel
{
    public string Name { get; private set; } = "";

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var category = await db.Categories.FindAsync(id);
        if (category is null) return NotFound();
        Name = category.Name;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        try
        {
            await db.Categories.Where(c => c.CategoryID == id).ExecuteDeleteAsync();
            TempData["SuccessMessage"] = "The category was deleted.";
        }
        catch (SqlException error) when (error.IsStillInUse())
        {
            TempData["ErrorMessage"] = "This category still has products. Move or delete them first.";
        }

        return RedirectToPage("Index");
    }
}
