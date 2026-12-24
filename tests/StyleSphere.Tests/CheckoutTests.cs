using System.Net;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Models;

namespace StyleSphere.Tests;

[Collection(ShopCollection.Name)]
public class CheckoutTests(ShopFixture shop)
{
    private Task<Order> LastOrderAsync(Browser customer) => shop.QueryAsync(db => db.Orders
        .Include(o => o.OrderItems).Include(o => o.Payments).Include(o => o.Shipments)
        .Where(o => o.User!.Email == customer.Email).OrderByDescending(o => o.OrderID).FirstAsync());

    private Task<int> OrderCountAsync(Browser customer) =>
        shop.QueryAsync(db => db.Orders.CountAsync(o => o.User!.Email == customer.Email));

    private Task<int> StockAsync(int productId) =>
        shop.QueryAsync(db => db.Products.Where(p => p.ProductID == productId).Select(p => p.Stock).SingleAsync());

    [Fact]
    public async Task The_order_and_payment_include_the_tax_the_cart_showed()
    {
        var customer = await shop.NewCustomerAsync();
        var cart = await customer.AddToCartAsync(await shop.NewProductAsync(price: 100m), 2);

        await customer.PlaceOrderAsync();
        var order = await LastOrderAsync(customer);

        Assert.Contains("$228.00", cart.Text);
        Assert.Equal(228.00m, order.TotalAmount);
        Assert.Equal(228.00m, Assert.Single(order.Payments).Amount);
    }

    [Fact]
    public async Task Placing_an_order_takes_the_stock_and_empties_the_cart()
    {
        var customer = await shop.NewCustomerAsync();
        var product = await shop.NewProductAsync(stock: 5);
        await customer.AddToCartAsync(product, 2);

        var page = await customer.PlaceOrderAsync();

        Assert.Contains("Order placed successfully", page.Text);
        Assert.Equal(3, await StockAsync(product));
        Assert.Contains("Your cart is empty", (await customer.OpenAsync("/cart")).Text);
        Assert.Equal("Processing", Assert.Single((await LastOrderAsync(customer)).Shipments).Delivery);
    }

    [Fact]
    public async Task Two_customers_cannot_both_buy_the_last_item()
    {
        var product = await shop.NewProductAsync(stock: 1);
        var customers = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => shop.NewCustomerAsync()));
        await Task.WhenAll(customers.Select(c => c.AddToCartAsync(product)));

        var results = await Task.WhenAll(customers.Select(c => c.PlaceOrderAsync()));

        Assert.All(results, page => Assert.Equal(HttpStatusCode.OK, page.Status));
        Assert.Equal(1, await shop.QueryAsync(db => db.OrderItems.CountAsync(i => i.ProductID == product)));
        Assert.Equal(0, await StockAsync(product));
        Assert.Equal(1, (await Task.WhenAll(customers.Select(OrderCountAsync))).Sum());
    }

    [Fact]
    public async Task Pressing_the_button_twice_places_one_order()
    {
        var customer = await shop.NewCustomerAsync();
        await customer.AddToCartAsync(await shop.NewProductAsync(stock: 10));

        await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => customer.PlaceOrderAsync()));

        Assert.Equal(1, await OrderCountAsync(customer));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public async Task A_quantity_below_one_is_refused_and_changes_nothing(int quantity)
    {
        var customer = await shop.NewCustomerAsync();
        var product = await shop.NewProductAsync();
        await customer.AddToCartAsync(product, 2);

        var added = await customer.AddToCartAsync(product, quantity);
        var updated = await customer.SubmitAsync("/cart", new()
        {
            ["productId"] = product.ToString(), ["quantity"] = quantity.ToString(),
        }, "/cart?handler=UpdateQuantity");

        Assert.Equal(HttpStatusCode.OK, added.Status);
        Assert.Equal(HttpStatusCode.OK, updated.Status);
        Assert.Equal(2, await shop.QueryAsync(db =>
            db.CartItems.Where(i => i.ProductID == product).Select(i => i.Quantity).SingleAsync()));
    }

    [Fact]
    public async Task The_cart_cannot_hold_more_than_the_stock()
    {
        var customer = await shop.NewCustomerAsync();
        var product = await shop.NewProductAsync(stock: 3);

        var page = await customer.AddToCartAsync(product, 4);

        Assert.Contains("Only 3", page.Text);
        Assert.False(await shop.QueryAsync(db => db.CartItems.AnyAsync(i => i.ProductID == product)));
    }

    [Fact]
    public async Task Cart_lines_can_be_updated_and_removed()
    {
        var customer = await shop.NewCustomerAsync();
        var product = await shop.NewProductAsync(price: 10m, stock: 5);
        await customer.AddToCartAsync(product);
        Task<PageResult> Send(string handler, string quantity) => customer.SubmitAsync("/cart", new()
        {
            ["productId"] = product.ToString(), ["quantity"] = quantity,
        }, $"/cart?handler={handler}");

        var updated = await Send("UpdateQuantity", "3");
        var removed = await Send("Remove", "0");

        Assert.Contains("$34.20", updated.Text);
        Assert.Contains("Your cart is empty", removed.Text);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Magic beans")]
    public async Task An_unknown_payment_method_is_refused(string method)
    {
        var customer = await shop.NewCustomerAsync();
        await customer.AddToCartAsync(await shop.NewProductAsync(price: 100m));

        var page = await customer.PlaceOrderAsync(method);

        Assert.Contains("payment method", page.Text);
        Assert.Contains("$114.00", page.Text);
        Assert.Equal(0, await OrderCountAsync(customer));
    }

    [Theory]
    [InlineData("Cash", "Pending")]
    [InlineData("Debit Card", "Completed")]
    public async Task Cash_is_paid_on_delivery_and_cards_at_once(string method, string status)
    {
        var customer = await shop.NewCustomerAsync();
        await customer.AddToCartAsync(await shop.NewProductAsync());

        await customer.PlaceOrderAsync(method);

        Assert.Equal(status, Assert.Single((await LastOrderAsync(customer)).Payments).Status);
    }

    [Fact]
    public async Task An_empty_cart_cannot_be_ordered()
    {
        var customer = await shop.NewCustomerAsync();

        Assert.Contains("Your cart is empty", (await customer.PlaceOrderAsync()).Text);
        Assert.Equal(0, await OrderCountAsync(customer));
    }
}
