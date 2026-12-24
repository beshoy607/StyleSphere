using Microsoft.EntityFrameworkCore;
using StyleSphere.Models;

namespace StyleSphere.Data;

public static class Carts
{
    public static IQueryable<CartItem> CartOf(this AppDbContext db, int userId) => db.CartItems.AsNoTracking()
        .Include(i => i.Product).Where(i => i.Cart!.UserID == userId).OrderBy(i => i.CartItemID);
}
