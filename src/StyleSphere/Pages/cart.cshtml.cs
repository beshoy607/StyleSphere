using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Models;
using StyleSphere.Services;

namespace StyleSphere.Pages;

public class cartModel(AppDbContext db) : PageModel
{
    public IReadOnlyList<CartItem> Items { get; private set; } = [];

    public async Task OnGetAsync() => Items = await db.CartOf(HttpContext.CurrentUserId()).ToListAsync();

    public async Task<IActionResult> OnPostUpdateQuantityAsync(int productId, int quantity)
    {
        var item = await db.CartOf(HttpContext.CurrentUserId()).AsTracking()
            .FirstOrDefaultAsync(i => i.ProductID == productId);
        if (item is null) TempData["ErrorMessage"] = "That product is no longer in your cart.";
        else if (quantity < 1) TempData["ErrorMessage"] = "Quantity must be at least 1.";
        else if (quantity > item.Product!.Stock) TempData["ErrorMessage"] = $"Only {item.Product.Stock} in stock.";
        else
        {
            item.Quantity = quantity;
            await db.SaveChangesAsync();
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRemoveAsync(int productId)
    {
        var userId = HttpContext.CurrentUserId();
        await db.CartItems.Where(i => i.Cart!.UserID == userId && i.ProductID == productId).ExecuteDeleteAsync();
        return RedirectToPage();
    }
}
