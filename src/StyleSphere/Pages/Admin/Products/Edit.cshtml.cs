using Microsoft.AspNetCore.Mvc;
using StyleSphere.Data;
using StyleSphere.Services;

namespace StyleSphere.Pages.Admin.Products;

public class EditModel(AppDbContext db, ProductImages images) : ProductFormModel(db, images)
{
    private readonly AppDbContext _db = db;

    public async Task<IActionResult> OnGetAsync(int id) => await FindAsync(id) ? await ShowAsync() : NotFound();

    public async Task<IActionResult> OnPostAsync(int id, ProductForm form) =>
        await FindAsync(id) ? await SaveAsync(form) : NotFound();

    private async Task<bool> FindAsync(int id)
    {
        var product = await _db.Products.FindAsync(id);
        Product = product ?? Product;
        return product is not null;
    }
}
