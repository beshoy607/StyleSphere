using System.Net;
using Microsoft.EntityFrameworkCore;

namespace StyleSphere.Tests;

[Collection(ShopCollection.Name)]
public class AdminTests(ShopFixture shop)
{
    private static readonly byte[] TinyPng = Convert.FromBase64String(
        "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==");

    private async Task<int> NewOrderAsync(int product, int quantity = 1, string method = "Cash")
    {
        var customer = await shop.NewCustomerAsync();
        await customer.AddToCartAsync(product, quantity);
        await customer.PlaceOrderAsync(method);
        return await shop.QueryAsync(db =>
            db.Orders.Where(o => o.User!.Email == customer.Email).Select(o => o.OrderID).SingleAsync());
    }

    private static Task<PageResult> SetStatusAsync(Browser admin, int order, string status) =>
        admin.SubmitAsync("/Admin/Orders", new()
        {
            ["orderId"] = order.ToString(), ["status"] = status, ["shipperId"] = "1",
        });

    private Task<string[]> StateAsync(int order) => shop.QueryAsync(db => db.Orders.Where(o => o.OrderID == order)
        .Select(o => new[] { o.Status, o.Payments.First().Status, o.Shipments.First().Delivery }).SingleAsync());

    [Fact]
    public async Task An_order_moves_from_processing_to_delivered()
    {
        var admin = await shop.NewAdminAsync();
        var order = await NewOrderAsync(await shop.NewProductAsync());

        await SetStatusAsync(admin, order, "Shipped");
        var shipped = await StateAsync(order);
        await SetStatusAsync(admin, order, "Completed");
        var completed = await StateAsync(order);

        Assert.Equal(["Shipped", "Pending", "In Transit"], shipped);
        Assert.Equal(["Completed", "Completed", "Delivered"], completed);
    }

    [Fact]
    public async Task Cancelling_returns_the_stock_and_refunds_the_card_once()
    {
        var admin = await shop.NewAdminAsync();
        var product = await shop.NewProductAsync(stock: 5);
        var order = await NewOrderAsync(product, 2, "Credit Card");

        await SetStatusAsync(admin, order, "Cancelled");
        await SetStatusAsync(admin, order, "Cancelled");

        Assert.Equal(["Cancelled", "Refunded", "Cancelled"], await StateAsync(order));
        Assert.Equal(5, await shop.QueryAsync(db =>
            db.Products.Where(p => p.ProductID == product).Select(p => p.Stock).SingleAsync()));
    }

    [Theory]
    [InlineData("Completed")]
    [InlineData("Lost")]
    public async Task A_new_order_cannot_jump_to_another_status(string status)
    {
        var admin = await shop.NewAdminAsync();
        var order = await NewOrderAsync(await shop.NewProductAsync());

        await SetStatusAsync(admin, order, status);

        Assert.Equal("Processing", (await StateAsync(order))[0]);
    }

    [Theory]
    [InlineData("/Admin/Products/Delete/", "White Sneakers", "has been ordered")]
    [InlineData("/Admin/Categories/Delete/", "Shoes", "still has products")]
    [InlineData("/Admin/Users/Delete/", "John Doe", "has orders")]
    public async Task Records_that_are_in_use_are_kept(string path, string name, string reason)
    {
        var admin = await shop.NewAdminAsync();
        var id = path.Contains("Products") ? await shop.ProductIdAsync(name)
            : path.Contains("Users") ? await shop.QueryAsync(db => db.Users.Where(u => u.Name == name).Select(u => u.UserID).SingleAsync())
            : await shop.QueryAsync(db => db.Categories.Where(c => c.Name == name).Select(c => c.CategoryID).SingleAsync());

        var page = await admin.SubmitAsync(path + id, new() { ["id"] = id.ToString() });

        Assert.Equal(HttpStatusCode.OK, page.Status);
        Assert.Contains(reason, page.Text);
    }

    [Fact]
    public async Task Admins_cannot_delete_or_demote_themselves()
    {
        var admin = await shop.NewAdminAsync();

        await admin.SubmitAsync("/Admin/Users/Delete/1", new() { ["id"] = "1" });
        await admin.SubmitAsync("/Admin/Users/Edit/1", new()
        {
            ["userId"] = "1", ["name"] = "Demo Admin", ["email"] = "admin@stylesphere.example", ["role"] = "Customer",
        });

        Assert.Equal("Admin", await shop.QueryAsync(db =>
            db.Users.Where(u => u.UserID == 1).Select(u => u.Role).SingleAsync()));
    }

    [Fact]
    public async Task Admins_can_create_edit_and_delete_a_user()
    {
        var admin = await shop.NewAdminAsync();
        var email = $"{Guid.NewGuid():N}@test.example";
        var form = new Dictionary<string, string>
        {
            ["name"] = "New Person", ["email"] = email, ["password"] = "test-password", ["role"] = "Customer",
        };

        await admin.SubmitAsync("/Admin/Users/Create", form);
        var user = await shop.QueryAsync(db => db.Users.AsNoTracking().SingleAsync(u => u.Email == email));
        var id = user.UserID.ToString();
        await admin.SubmitAsync($"/Admin/Users/Edit/{id}",
            new() { ["userId"] = id, ["name"] = "Renamed", ["email"] = email, ["role"] = "Customer" });
        var login = await shop.NewVisitor().SubmitAsync("/login", new() { ["email"] = email, ["password"] = "test-password" });
        await admin.SubmitAsync($"/Admin/Users/Delete/{id}", new() { ["id"] = id });

        Assert.DoesNotContain("test-password", user.Password);
        Assert.Contains("Welcome, Renamed", login.Text);
        Assert.False(await shop.QueryAsync(db => db.Users.AnyAsync(u => u.Email == email)));
    }

    [Fact]
    public async Task Admins_can_create_edit_and_delete_a_category()
    {
        var admin = await shop.NewAdminAsync();
        await admin.SubmitAsync("/Admin/Categories/Create", new() { ["name"] = "Sportswear", ["description"] = "" });
        var duplicate = await admin.SubmitAsync("/Admin/Categories/Create", new() { ["name"] = "sportswear" });
        var id = (await shop.QueryAsync(db => db.Categories.Where(c => c.Name == "Sportswear").Select(c => c.CategoryID).SingleAsync())).ToString();

        await admin.SubmitAsync($"/Admin/Categories/Edit/{id}", new() { ["categoryId"] = id, ["name"] = "Sport" });
        var list = await admin.OpenAsync("/Admin/Categories");
        await admin.SubmitAsync($"/Admin/Categories/Delete/{id}", new() { ["id"] = id });

        Assert.Contains("already exists", duplicate.Text);
        Assert.Contains("Sport", list.Text);
        Assert.False(await shop.QueryAsync(db => db.Categories.AnyAsync(c => c.Name == "Sport")));
    }

    [Fact]
    public async Task An_uploaded_image_gets_a_name_of_its_own_and_can_be_opened()
    {
        var admin = await shop.NewAdminAsync();
        var name = $"Pictured {Guid.NewGuid():N}";
        var form = new Dictionary<string, string>
        {
            ["name"] = name, ["price"] = "12.50", ["stock"] = "3", ["categoryId"] = "1",
        };

        await admin.SubmitFileAsync("/Admin/Products/Create", form, "../../evil.png", TinyPng);
        var product = await shop.QueryAsync(db => db.Products.AsNoTracking().SingleAsync(p => p.Name == name));
        var image = await admin.OpenAsync($"/images/products/{product.ImageName}");
        await admin.SubmitAsync($"/Admin/Products/Delete/{product.ProductID}", new() { ["id"] = product.ProductID.ToString() });
        var afterDelete = await admin.OpenAsync($"/images/products/{product.ImageName}");

        Assert.DoesNotContain("evil", product.ImageName);
        Assert.Equal(12.50m, product.Price);
        Assert.Equal(HttpStatusCode.OK, image.Status);
        Assert.Equal(HttpStatusCode.NotFound, afterDelete.Status);
    }

    [Fact]
    public async Task A_file_that_only_claims_to_be_an_image_is_refused()
    {
        var admin = await shop.NewAdminAsync();
        var name = $"Fake {Guid.NewGuid():N}";

        var page = await admin.SubmitFileAsync("/Admin/Products/Create", new()
        {
            ["name"] = name, ["price"] = "12.50", ["stock"] = "3", ["categoryId"] = "1",
        }, "page.png", "<script>alert(1)</script>"u8.ToArray());

        Assert.Contains("images are allowed", page.Text);
        Assert.False(await shop.QueryAsync(db => db.Products.AnyAsync(p => p.Name == name)));
    }

    [Theory]
    [InlineData("", "10", "1", "1")]
    [InlineData("Name", "0", "1", "1")]
    [InlineData("Name", "999999999999", "1", "1")]
    [InlineData("Name", "10", "-1", "1")]
    [InlineData("Name", "10", "1", "9999")]
    public async Task Invalid_products_are_refused(string name, string price, string stock, string category)
    {
        var admin = await shop.NewAdminAsync();
        var form = new Dictionary<string, string>
        {
            ["productId"] = "1", ["name"] = name, ["price"] = price, ["stock"] = stock, ["categoryId"] = category,
        };

        var created = await admin.SubmitAsync("/Admin/Products/Create", form);
        var edited = await admin.SubmitAsync("/Admin/Products/Edit/1", form);

        Assert.Equal((HttpStatusCode.OK, "/Admin/Products/Create"), (created.Status, created.Path));
        Assert.Equal((HttpStatusCode.OK, "/Admin/Products/Edit/1"), (edited.Status, edited.Path));
    }

    [Fact]
    public async Task Editing_a_product_saves_the_new_values()
    {
        var admin = await shop.NewAdminAsync();
        var id = await shop.NewProductAsync();

        await admin.SubmitAsync($"/Admin/Products/Edit/{id}", new()
        {
            ["productId"] = id.ToString(), ["name"] = "Edited", ["price"] = "77.25", ["stock"] = "9", ["categoryId"] = "2",
        });

        var product = await shop.QueryAsync(db => db.Products.AsNoTracking().SingleAsync(p => p.ProductID == id));
        Assert.Equal(("Edited", 77.25m, 9, 2), (product.Name, product.Price, product.Stock, product.CategoryID));
    }

    [Fact]
    public async Task The_report_shows_revenue_from_completed_orders_only()
    {
        var admin = await shop.NewAdminAsync();
        var expected = await shop.QueryAsync(db =>
            db.Orders.Where(o => o.Status == "Completed").SumAsync(o => o.TotalAmount));

        var page = await admin.OpenAsync("/Admin/Reports");

        Assert.Contains($"${expected:F2}", page.Text);
        Assert.Contains("Linen Shirt", page.Text);
    }
}
