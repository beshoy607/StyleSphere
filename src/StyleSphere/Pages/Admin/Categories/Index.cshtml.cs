using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Models;

namespace StyleSphere.Pages.Admin.Categories;

public class IndexModel(AppDbContext db) : PageModel
{
    public IReadOnlyList<Category> Categories { get; private set; } = [];

    public async Task OnGetAsync() =>
        Categories = await db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
}
