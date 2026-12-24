using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Models;
using StyleSphere.Services;

namespace StyleSphere.Pages.Admin;

public class OrdersModel(AppDbContext db, OrderService orderService) : PageModel
{
    private const int PageSize = 20;

    [FromQuery] public string? Status { get; set; }
    [FromQuery] public int PageNumber { get; set; } = 1;

    public int PageCount { get; private set; }
    public IReadOnlyList<Order> Orders { get; private set; } = [];
    public IReadOnlyList<Shipper> Shippers { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var orders = db.Orders.AsNoTracking();
        if (!string.IsNullOrEmpty(Status)) orders = orders.Where(o => o.Status == Status);

        PageCount = (int)Math.Ceiling(await orders.CountAsync() / (double)PageSize);
        PageNumber = Math.Clamp(PageNumber, 1, Math.Max(PageCount, 1));
        Orders = await orders.AsSplitQuery()
            .Include(o => o.User)
            .Include(o => o.OrderItems).ThenInclude(i => i.Product)
            .Include(o => o.Payments)
            .Include(o => o.Shipments).ThenInclude(s => s.Shipper)
            .OrderByDescending(o => o.OrderDate).ThenByDescending(o => o.OrderID)
            .Skip((PageNumber - 1) * PageSize).Take(PageSize)
            .ToListAsync();
        Shippers = await db.Shippers.AsNoTracking().OrderBy(s => s.Name).ToListAsync();
    }

    public async Task<IActionResult> OnPostAsync(
        [FromForm] int orderId, [FromForm(Name = "status")] string newStatus, [FromForm] int? shipperId)
    {
        var error = await orderService.ChangeStatusAsync(orderId, newStatus, shipperId);
        if (error is null) TempData["SuccessMessage"] = $"Order {orderId} is now {newStatus}.";
        else TempData["ErrorMessage"] = error;
        return RedirectToPage(new { Status, PageNumber });
    }
}
