using Microsoft.AspNetCore.Mvc;
using StyleSphere.Data;
using StyleSphere.Services;

namespace StyleSphere.Pages.Admin.Products;

public class CreateModel(AppDbContext db, ProductImages images) : ProductFormModel(db, images)
{
    private readonly AppDbContext _db = db;

    public Task<IActionResult> OnGetAsync() => ShowAsync();

    public Task<IActionResult> OnPostAsync(ProductForm form)
    {
        _db.Products.Add(Product);
        return SaveAsync(form);
    }
}
