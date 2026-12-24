using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Models;
using StyleSphere.Services;

namespace StyleSphere.Pages;

public class PlaceOrderModel(AppDbContext db, OrderService orders) : PageModel
{
    public OrderTotals Totals { get; private set; } = new(0, 0);

    public async Task<IActionResult> OnGetAsync()
    {
        var items = await db.CartOf(HttpContext.CurrentUserId()).ToListAsync();
        if (items.Count == 0) return RedirectToPage("/cart");
        Totals = OrderTotals.For(items);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string? paymentMethod)
    {
        if (paymentMethod is null || !PaymentMethod.All.Contains(paymentMethod))
        {
            ViewData["ErrorMessage"] = "Please select a payment method.";
            return await OnGetAsync();
        }

        var error = await orders.PlaceAsync(HttpContext.CurrentUserId(), paymentMethod);
        if (error is not null)
        {
            TempData["ErrorMessage"] = error;
            return RedirectToPage("/cart");
        }

        TempData["SuccessMessage"] = "Order placed successfully.";
        return RedirectToPage("/Orders");
    }
}
