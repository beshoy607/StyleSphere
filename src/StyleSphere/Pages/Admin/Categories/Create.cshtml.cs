using Microsoft.AspNetCore.Mvc;
using StyleSphere.Data;

namespace StyleSphere.Pages.Admin.Categories;

public class CreateModel(AppDbContext db) : CategoryFormModel(db)
{
    private readonly AppDbContext _db = db;

    public void OnGet()
    {
    }

    public Task<IActionResult> OnPostAsync(string? name, string? description)
    {
        _db.Categories.Add(Category);
        return SaveAsync(name, description);
    }
}
