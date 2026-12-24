namespace StyleSphere.Models;

public static class OrderStatus
{
    public const string Processing = "Processing";
    public const string Shipped = "Shipped";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";

    public static readonly IReadOnlyList<string> All = [Processing, Shipped, Completed, Cancelled];

    // The statuses an order may move to from where it is now.
    public static IReadOnlyList<string> NextFrom(string status) => status switch
    {
        Processing => [Shipped, Cancelled],
        Shipped => [Completed, Cancelled],
        _ => [],
    };
}

public static class PaymentMethod
{
    public const string Cash = "Cash";
    public static readonly IReadOnlyList<string> All = ["Credit Card", "Debit Card", Cash];
}

public static class PaymentStatus
{
    public const string Pending = "Pending";
    public const string Completed = "Completed";
    public const string Failed = "Failed";
    public const string Refunded = "Refunded";
}

public static class DeliveryStatus
{
    public const string Processing = "Processing";
    public const string InTransit = "In Transit";
    public const string Delivered = "Delivered";
    public const string Cancelled = "Cancelled";
}

public class Cart
{
    public int CartID { get; set; }
    public int UserID { get; set; }
    public User? User { get; set; }
    public ICollection<CartItem> CartItems { get; set; } = [];
}

public class CartItem
{
    public int CartItemID { get; set; }
    public int CartID { get; set; }
    public Cart? Cart { get; set; }
    public int ProductID { get; set; }
    public Product? Product { get; set; }
    public int Quantity { get; set; }
}

public class Order
{
    public int OrderID { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = OrderStatus.Processing;

    // What the customer pays: the items plus tax.
    public decimal TotalAmount { get; set; }

    public int UserID { get; set; }
    public User? User { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = [];
    public ICollection<Payment> Payments { get; set; } = [];
    public ICollection<Shipment> Shipments { get; set; } = [];
}

public class OrderItem
{
    public int OrderItemID { get; set; }
    public int OrderID { get; set; }
    public Order? Order { get; set; }
    public int ProductID { get; set; }
    public Product? Product { get; set; }
    public int Quantity { get; set; }

    // Copied from the product when the order is placed.
    public decimal Price { get; set; }
}

public class Payment
{
    public int PaymentID { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string Method { get; set; } = "";
    public string Status { get; set; } = PaymentStatus.Pending;
    public int OrderID { get; set; }
    public Order? Order { get; set; }
}

public class Shipment
{
    public int ShipmentID { get; set; }
    public string Delivery { get; set; } = DeliveryStatus.Processing;
    public int? ShipperID { get; set; }
    public Shipper? Shipper { get; set; }
    public int OrderID { get; set; }
    public Order? Order { get; set; }
}

public class Shipper
{
    public int ShipperID { get; set; }
    public string Name { get; set; } = "";
    public string? Address { get; set; }
    public ICollection<Shipment> Shipments { get; set; } = [];
}
