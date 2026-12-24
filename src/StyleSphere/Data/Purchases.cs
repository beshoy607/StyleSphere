using Microsoft.EntityFrameworkCore;
using StyleSphere.Models;

namespace StyleSphere.Data;

public static class Purchases
{
    public static Task<bool> HasReceivedAsync(this AppDbContext db, int userId, int productId) =>
        db.OrderItems.AnyAsync(i => i.ProductID == productId
            && i.Order!.UserID == userId && i.Order.Status == OrderStatus.Completed);
}
