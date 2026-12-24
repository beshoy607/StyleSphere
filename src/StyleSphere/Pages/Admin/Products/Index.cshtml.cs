using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Models;

namespace StyleSphere.Pages.Admin.Products;

public class IndexModel(AppDbContext db) : PageModel
{
    public IReadOnlyList<Product> Products { get; private set; } = [];

    public async Task OnGetAsync() => Products = await db.Products.AsNoTracking()
        .Include(p => p.Category).OrderBy(p => p.Name).ToListAsync();
}
