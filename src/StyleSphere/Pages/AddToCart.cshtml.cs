using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Models;
using StyleSphere.Services;

namespace StyleSphere.Pages;

public class AddToCartModel(AppDbContext db) : PageModel
{
    public IActionResult OnGet() => RedirectToPage("/Products");

    public async Task<IActionResult> OnPostAsync(int productId, int quantity = 1)
    {
        var product = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductID == productId);
        if (product is null) return Refuse("Product not found.");
        if (quantity < 1) return Refuse("Quantity must be at least 1.");

        var userId = HttpContext.CurrentUserId();
        var cart = await db.Carts.Include(c => c.CartItems).FirstOrDefaultAsync(c => c.UserID == userId)
            ?? db.Carts.Add(new Cart { UserID = userId }).Entity;
        var line = cart.CartItems.FirstOrDefault(i => i.ProductID == productId);
        var inCart = line?.Quantity ?? 0;
        if (quantity > product.Stock - inCart)
            return Refuse($"Only {product.Stock} of {product.Name} in stock, and you have {inCart} in your cart.");

        if (line is null) cart.CartItems.Add(new CartItem { ProductID = productId, Quantity = quantity });
        else line.Quantity += quantity;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException error) when (error.IsDuplicate())
        {
            // Two clicks at the same moment: the other one has already added it.
            return RedirectToPage("/cart");
        }

        TempData["SuccessMessage"] = $"{product.Name} was added to your cart.";
        return RedirectToPage("/cart");
    }

    private RedirectToPageResult Refuse(string reason)
    {
        TempData["ErrorMessage"] = reason;
        return RedirectToPage("/Products");
    }
}
