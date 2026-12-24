using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Models;

namespace StyleSphere.Pages.Admin;

public record MonthRow(DateOnly Month, int Orders, decimal Revenue);
public record SalesRow(string Name, int Units, decimal Revenue);
public record CategoryRow(string Name, int Products);

// Each report is one query that SQL Server adds up. database/03_queries.sql has
// the same questions, and more, written as SQL.
public class ReportsModel(AppDbContext db) : PageModel
{
    public const int LowStock = 10;
    private const int BestSellerCount = 10;

    public decimal Revenue { get; private set; }
    public IReadOnlyList<MonthRow> Months { get; private set; } = [];
    public IReadOnlyList<SalesRow> BestSellers { get; private set; } = [];
    public IReadOnlyList<Product> LowStockProducts { get; private set; } = [];
    public IReadOnlyDictionary<string, int> OrdersByStatus { get; private set; } = new Dictionary<string, int>();
    public IReadOnlyList<CategoryRow> ProductsByCategory { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var completed = db.Orders.AsNoTracking().Where(o => o.Status == OrderStatus.Completed);
        Revenue = await completed.SumAsync(o => o.TotalAmount);

        var months = await completed.GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g => new { g.Key.Year, g.Key.Month, Orders = g.Count(), Revenue = g.Sum(o => o.TotalAmount) })
            .ToListAsync();
        Months = months.Select(m => new MonthRow(new DateOnly(m.Year, m.Month, 1), m.Orders, m.Revenue)).ToList();

        var sales = await db.OrderItems.AsNoTracking().Where(i => i.Order!.Status == OrderStatus.Completed)
            .GroupBy(i => new { i.ProductID, i.Product!.Name })
            .Select(g => new { g.Key.Name, Units = g.Sum(i => i.Quantity), Revenue = g.Sum(i => i.Quantity * i.Price) })
            .OrderByDescending(s => s.Units).ThenBy(s => s.Name).Take(BestSellerCount).ToListAsync();
        BestSellers = sales.Select(s => new SalesRow(s.Name, s.Units, s.Revenue)).ToList();

        LowStockProducts = await db.Products.AsNoTracking().Include(p => p.Category)
            .Where(p => p.Stock <= LowStock).OrderBy(p => p.Stock).ThenBy(p => p.Name).ToListAsync();
        OrdersByStatus = await db.Orders.GroupBy(o => o.Status)
            .Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(g => g.Key, g => g.Count);
        ProductsByCategory = await db.Categories.OrderBy(c => c.Name)
            .Select(c => new CategoryRow(c.Name, c.Products.Count)).ToListAsync();
    }
}
