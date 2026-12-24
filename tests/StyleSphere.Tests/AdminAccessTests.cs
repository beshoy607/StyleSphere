using System.Net;
using Microsoft.EntityFrameworkCore;

namespace StyleSphere.Tests;

[Collection(ShopCollection.Name)]
public class AdminAccessTests(ShopFixture shop)
{
    public static TheoryData<string> AdminPages => new(
        "/Admin", "/Admin/Reports", "/Admin/Orders", "/Admin/Users", "/Admin/Users/Create", "/Admin/Users/Edit/2",
        "/Admin/Users/Delete/2", "/Admin/Products", "/Admin/Products/Create", "/Admin/Products/Edit/1",
        "/Admin/Products/Delete/1", "/Admin/Categories", "/Admin/Categories/Create", "/Admin/Categories/Edit/1",
        "/Admin/Categories/Delete/1");

    [Theory]
    [MemberData(nameof(AdminPages))]
    public async Task Visitors_are_sent_to_the_login_page(string path)
    {
        Assert.StartsWith("/login", (await shop.NewVisitor().OpenAsync(path)).Path);
    }

    [Theory]
    [MemberData(nameof(AdminPages))]
    public async Task Customers_are_refused(string path)
    {
        var customer = await shop.NewCustomerAsync();

        Assert.Equal(HttpStatusCode.Forbidden, (await customer.OpenAsync(path)).Status);
    }

    [Theory]
    [MemberData(nameof(AdminPages))]
    public async Task Admins_can_open_every_admin_page(string path)
    {
        var admin = await shop.NewAdminAsync();

        var page = await admin.OpenAsync(path);

        Assert.Equal(HttpStatusCode.OK, page.Status);
        Assert.Equal(path, page.Path);
    }

    [Fact]
    public async Task A_customer_cannot_create_an_admin_by_posting_the_form()
    {
        var customer = await shop.NewCustomerAsync();

        await customer.SubmitAsync("/Products", new()
        {
            ["name"] = "Intruder", ["email"] = "intruder@test.example",
            ["password"] = "test-password", ["role"] = "Admin",
        }, "/Admin/Users/Create");

        Assert.False(await shop.QueryAsync(db => db.Users.AnyAsync(u => u.Email == "intruder@test.example")));
    }

    [Fact]
    public async Task An_admin_who_loses_the_role_loses_access_at_once()
    {
        var user = await shop.NewCustomerAsync();
        Task SetRole(string role) => shop.QueryAsync(db => db.Users.Where(u => u.Email == user.Email)
            .ExecuteUpdateAsync(set => set.SetProperty(u => u.Role, role)));

        await SetRole("Admin");
        var asAdmin = await user.OpenAsync("/Admin/Reports");
        await SetRole("Customer");
        var after = await user.OpenAsync("/Admin/Reports");

        Assert.Equal(HttpStatusCode.OK, asAdmin.Status);
        Assert.Equal(HttpStatusCode.Forbidden, after.Status);
    }
}
