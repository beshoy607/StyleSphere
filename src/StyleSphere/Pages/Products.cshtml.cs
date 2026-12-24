using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Models;

namespace StyleSphere.Pages;

public class ProductsModel(AppDbContext db) : PageModel
{
    private const int PageSize = 12;

    public static readonly IReadOnlyList<(string Value, string Label)> SortOptions =
        [("newest", "Newest"), ("name", "Name"), ("price-asc", "Price, low to high"), ("price-desc", "Price, high to low")];

    [BindProperty(SupportsGet = true)] public string? Search { get; set; }
    [BindProperty(SupportsGet = true)] public int? CategoryId { get; set; }
    [BindProperty(SupportsGet = true)] public string? Sort { get; set; }
    [BindProperty(SupportsGet = true)] public int PageNumber { get; set; } = 1;

    public int PageCount { get; private set; }
    public IReadOnlyList<Category> Categories { get; private set; } = [];
    public IReadOnlyList<Product> Products { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Categories = await db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();

        var matches = db.Products.AsNoTracking();
        if (CategoryId is not null) matches = matches.Where(p => p.CategoryID == CategoryId);
        if (!string.IsNullOrWhiteSpace(Search))
        {
            var words = Search.Trim();
            matches = matches.Where(p => p.Name.Contains(words) || p.Description!.Contains(words));
        }

        PageCount = (int)Math.Ceiling(await matches.CountAsync() / (double)PageSize);
        PageNumber = Math.Clamp(PageNumber, 1, Math.Max(PageCount, 1));
        Products = await Sorted(matches).Include(p => p.Category)
            .Skip((PageNumber - 1) * PageSize).Take(PageSize).ToListAsync();
    }

    // Ends with the ID, so products with the same price do not move between pages.
    private IQueryable<Product> Sorted(IQueryable<Product> products) => Sort switch
    {
        "name" => products.OrderBy(p => p.Name).ThenBy(p => p.ProductID),
        "price-asc" => products.OrderBy(p => p.Price).ThenBy(p => p.ProductID),
        "price-desc" => products.OrderByDescending(p => p.Price).ThenBy(p => p.ProductID),
        _ => products.OrderByDescending(p => p.ProductID),
    };
}
