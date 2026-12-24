using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Services;

namespace StyleSphere.Pages.Admin.Products;

public class DeleteModel(AppDbContext db, ProductImages images) : PageModel
{
    public string Name { get; private set; } = "";

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null) return NotFound();
        Name = product.Name;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var product = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductID == id);
        if (product is null) return NotFound();
        try
        {
            await db.Products.Where(p => p.ProductID == id).ExecuteDeleteAsync();
            images.Delete(product.ImageName);
            TempData["SuccessMessage"] = $"{product.Name} was deleted.";
        }
        catch (SqlException error) when (error.IsStillInUse())
        {
            TempData["ErrorMessage"] =
                $"{product.Name} has been ordered, so old orders still need it. Set its stock to 0 instead.";
        }

        return RedirectToPage("Index");
    }
}
