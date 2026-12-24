using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Models;
using StyleSphere.Services;

namespace StyleSphere.Pages;

public class OrdersModel(AppDbContext db) : PageModel
{
    public IReadOnlyList<Order> Orders { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var userId = HttpContext.CurrentUserId();
        Orders = await db.Orders.AsNoTracking().AsSplitQuery()
            .Include(o => o.OrderItems).ThenInclude(i => i.Product)
            .Include(o => o.Payments)
            .Where(o => o.UserID == userId)
            .OrderByDescending(o => o.OrderDate).ThenByDescending(o => o.OrderID)
            .ToListAsync();
    }
}
