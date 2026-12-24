using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Models;

namespace StyleSphere.Services;

public class OrderService(AppDbContext db)
{
    // Turns the cart into an order. Returns null, or the reason it could not.
    public Task<string?> PlaceAsync(int userId, string paymentMethod) => InTransactionAsync(async () =>
    {
        var items = await db.CartItems.AsNoTracking().Include(i => i.Product)
            .Where(i => i.Cart!.UserID == userId)
            .OrderBy(i => i.ProductID) // the same order for everyone, so two checkouts cannot deadlock
            .ToListAsync();
        if (items.Count == 0) return "Your cart is empty.";

        // Emptying the cart first makes a second click wait here and then find nothing to order.
        var itemIds = items.Select(i => i.CartItemID).ToList();
        var removed = await db.CartItems.Where(i => itemIds.Contains(i.CartItemID)).ExecuteDeleteAsync();
        if (removed != items.Count) return "Your cart changed while the order was being placed.";

        foreach (var item in items)
        {
            // Checks and takes the stock in one statement, so the last item is sold once.
            var taken = await db.Products
                .Where(p => p.ProductID == item.ProductID && p.Stock >= item.Quantity)
                .ExecuteUpdateAsync(set => set.SetProperty(p => p.Stock, p => p.Stock - item.Quantity));
            if (taken == 0) return $"There is not enough stock for {item.Product!.Name}. Please update your cart.";
        }

        var total = OrderTotals.For(items).Total;
        db.Orders.Add(new Order
        {
            UserID = userId,
            OrderDate = DateTime.Today,
            TotalAmount = total,
            OrderItems = items.Select(i => new OrderItem
            {
                ProductID = i.ProductID, Quantity = i.Quantity, Price = i.Product!.Price,
            }).ToList(),
            Payments =
            [
                new Payment
                {
                    Amount = total,
                    PaymentDate = DateTime.Today,
                    Method = paymentMethod,
                    Status = paymentMethod == PaymentMethod.Cash ? PaymentStatus.Pending : PaymentStatus.Completed,
                },
            ],
            Shipments = [new Shipment()],
        });
        await db.SaveChangesAsync();
        return null;
    });

    // Moves an order one step, with its payment, shipment and stock.
    public Task<string?> ChangeStatusAsync(int orderId, string newStatus, int? shipperId) => InTransactionAsync(async () =>
    {
        var order = await db.Orders.AsNoTracking().Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.OrderID == orderId);
        if (order is null) return "Order not found.";
        if (!OrderStatus.NextFrom(order.Status).Contains(newStatus))
            return $"An order that is {order.Status} cannot become {newStatus}.";
        if (newStatus == OrderStatus.Shipped && !await db.Shippers.AnyAsync(s => s.ShipperID == shipperId))
            return "Choose a shipper first.";

        // Only one of two admins working on the same order gets past this line.
        var changed = await db.Orders.Where(o => o.OrderID == orderId && o.Status == order.Status)
            .ExecuteUpdateAsync(set => set.SetProperty(o => o.Status, newStatus));
        if (changed == 0) return "Someone else has just changed this order.";

        await UpdateShipmentAsync(orderId, newStatus, shipperId);
        await UpdatePaymentAsync(orderId, newStatus);
        if (newStatus == OrderStatus.Cancelled) await ReturnStockAsync(order.OrderItems);
        return null;
    });

    private Task UpdateShipmentAsync(int orderId, string newStatus, int? shipperId)
    {
        var shipments = db.Shipments.Where(s => s.OrderID == orderId);
        return newStatus switch
        {
            OrderStatus.Shipped => shipments.ExecuteUpdateAsync(set => set
                .SetProperty(s => s.Delivery, DeliveryStatus.InTransit).SetProperty(s => s.ShipperID, shipperId)),
            OrderStatus.Completed => shipments.ExecuteUpdateAsync(set =>
                set.SetProperty(s => s.Delivery, DeliveryStatus.Delivered)),
            _ => shipments.ExecuteUpdateAsync(set => set.SetProperty(s => s.Delivery, DeliveryStatus.Cancelled)),
        };
    }

    private Task UpdatePaymentAsync(int orderId, string newStatus)
    {
        var payments = db.Payments.Where(p => p.OrderID == orderId);
        return newStatus switch
        {
            OrderStatus.Completed => payments.ExecuteUpdateAsync(set =>
                set.SetProperty(p => p.Status, PaymentStatus.Completed)),
            OrderStatus.Cancelled => payments.ExecuteUpdateAsync(set => set.SetProperty(p => p.Status,
                p => p.Status == PaymentStatus.Completed ? PaymentStatus.Refunded : PaymentStatus.Failed)),
            _ => Task.CompletedTask,
        };
    }

    private async Task ReturnStockAsync(IEnumerable<OrderItem> items)
    {
        foreach (var item in items.OrderBy(i => i.ProductID))
        {
            await db.Products.Where(p => p.ProductID == item.ProductID)
                .ExecuteUpdateAsync(set => set.SetProperty(p => p.Stock, p => p.Stock + item.Quantity));
        }
    }

    // Commits when the work returns null and rolls everything back otherwise.
    // Retrying on a lost connection needs the whole transaction to be repeated,
    // which is what the execution strategy does.
    private Task<string?> InTransactionAsync(Func<Task<string?>> work) =>
        db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var transaction = await db.Database.BeginTransactionAsync();
            var error = await work();
            if (error is null) await transaction.CommitAsync();
            return error;
        });
}
