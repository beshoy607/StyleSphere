using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Models;
using StyleSphere.Services;

namespace StyleSphere.Pages.Admin.Products;

public record ProductForm(
    string? Name, string? Description, decimal Price, int Stock, int CategoryId, IFormFile? ImageFile);

// What adding and editing a product have in common.
public abstract class ProductFormModel(AppDbContext db, ProductImages images) : PageModel
{
    public Product Product { get; protected set; } = new();
    public IReadOnlyList<Category> Categories { get; private set; } = [];

    protected async Task<IActionResult> ShowAsync(string? error = null)
    {
        ViewData["ErrorMessage"] = error;
        Categories = await db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
        return Page();
    }

    protected async Task<IActionResult> SaveAsync(ProductForm form)
    {
        Product.Name = form.Name?.Trim() ?? "";
        Product.Description = form.Description?.Trim();
        Product.Price = form.Price;
        Product.Stock = form.Stock;
        Product.CategoryID = form.CategoryId;
        var error = Checks.FirstError(Product)
            ?? (await db.Categories.AnyAsync(c => c.CategoryID == form.CategoryId) ? null : "Choose a category.")
            ?? (form.ImageFile is null ? null : await ProductImages.CheckAsync(form.ImageFile));
        if (error is not null) return await ShowAsync(error);

        var oldImage = Product.ImageName;
        if (form.ImageFile is not null) Product.ImageName = await images.SaveAsync(form.ImageFile);
        await db.SaveChangesAsync();
        if (Product.ImageName != oldImage) images.Delete(oldImage);

        TempData["SuccessMessage"] = $"{Product.Name} was saved.";
        return RedirectToPage("Index");
    }
}
