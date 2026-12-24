using StyleSphere.Models;

namespace StyleSphere.Services;

// The one place that turns a cart into a price, so the cart page, the checkout
// page and the saved order always agree.
public record OrderTotals(decimal Subtotal, decimal Tax)
{
    public const decimal TaxRate = 0.14m;

    public decimal Total => Subtotal + Tax;

    public static OrderTotals For(IEnumerable<CartItem> items)
    {
        var subtotal = items.Sum(item => item.Quantity * item.Product!.Price);
        return new OrderTotals(subtotal, Math.Round(subtotal * TaxRate, 2, MidpointRounding.AwayFromZero));
    }
}
