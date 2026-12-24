using Microsoft.AspNetCore.Mvc;
using StyleSphere.Data;

namespace StyleSphere.Pages.Admin.Categories;

public class EditModel(AppDbContext db) : CategoryFormModel(db)
{
    private readonly AppDbContext _db = db;

    public async Task<IActionResult> OnGetAsync(int id) => await FindAsync(id) ? Page() : NotFound();

    public async Task<IActionResult> OnPostAsync(int id, string? name, string? description) =>
        await FindAsync(id) ? await SaveAsync(name, description) : NotFound();

    private async Task<bool> FindAsync(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        Category = category ?? Category;
        return category is not null;
    }
}
