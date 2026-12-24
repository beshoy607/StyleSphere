using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Models;

namespace StyleSphere.Pages;

public class IndexModel(AppDbContext db) : PageModel
{
    private const int NewProducts = 8;

    public IReadOnlyList<Product> Products { get; private set; } = [];

    public async Task OnGetAsync() => Products = await db.Products.AsNoTracking()
        .Include(p => p.Category)
        .Where(p => p.Stock > 0)
        .OrderByDescending(p => p.ProductID)
        .Take(NewProducts)
        .ToListAsync();
}
