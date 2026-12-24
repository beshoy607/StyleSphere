using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Models;

namespace StyleSphere.Pages.Admin;

public class IndexModel(AppDbContext db) : PageModel
{
    public int OrdersToShip { get; private set; }
    public int Orders { get; private set; }
    public int Products { get; private set; }
    public int Categories { get; private set; }
    public int Customers { get; private set; }

    public async Task OnGetAsync()
    {
        OrdersToShip = await db.Orders.CountAsync(o => o.Status == OrderStatus.Processing);
        Orders = await db.Orders.CountAsync();
        Products = await db.Products.CountAsync();
        Categories = await db.Categories.CountAsync();
        Customers = await db.Users.CountAsync(u => u.Role == Roles.Customer);
    }
}
