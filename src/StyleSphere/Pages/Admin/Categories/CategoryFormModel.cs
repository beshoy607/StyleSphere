using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Models;
using StyleSphere.Services;

namespace StyleSphere.Pages.Admin.Categories;

// What adding and editing a category have in common.
public abstract class CategoryFormModel(AppDbContext db) : PageModel
{
    public Category Category { get; protected set; } = new();

    protected async Task<IActionResult> SaveAsync(string? name, string? description)
    {
        (Category.Name, Category.Description) = (name?.Trim() ?? "", description?.Trim());
        var error = Checks.FirstError(Category);
        if (error is null)
        {
            try
            {
                await db.SaveChangesAsync();
                TempData["SuccessMessage"] = $"{Category.Name} was saved.";
                return RedirectToPage("Index");
            }
            catch (DbUpdateException duplicate) when (duplicate.IsDuplicate())
            {
                error = "Category name already exists. Please choose a different name.";
            }
        }

        ViewData["ErrorMessage"] = error;
        return Page();
    }
}
