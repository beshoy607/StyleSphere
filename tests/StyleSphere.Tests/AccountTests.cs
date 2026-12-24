using System.Net;
using Microsoft.EntityFrameworkCore;

namespace StyleSphere.Tests;

[Collection(ShopCollection.Name)]
public class AccountTests(ShopFixture shop)
{
    [Fact]
    public async Task Registering_stores_a_hash_and_not_the_password()
    {
        var customer = await shop.NewCustomerAsync();

        var stored = await shop.QueryAsync(db =>
            db.Users.Where(u => u.Email == customer.Email).Select(u => u.Password).SingleAsync());

        Assert.DoesNotContain("test-password", stored);
        Assert.True(stored.Length > 60);
    }

    [Fact]
    public async Task A_customer_can_log_in_again_with_the_password_they_chose()
    {
        var email = (await shop.NewCustomerAsync()).Email;

        var page = await shop.NewVisitor().SubmitAsync("/login",
            new() { ["email"] = email, ["password"] = "test-password" });

        Assert.Contains("Welcome, Test Customer", page.Text);
    }

    [Theory]
    [InlineData("john.doe@stylesphere.example", "wrong-password")]
    [InlineData("nobody@stylesphere.example", "demo-customer")]
    public async Task A_wrong_email_or_password_gets_the_same_message(string email, string password)
    {
        var page = await shop.NewVisitor().SubmitAsync("/login",
            new() { ["email"] = email, ["password"] = password });

        Assert.Contains("Invalid email or password", page.Text);
    }

    [Theory]
    [InlineData("/Products?sort=name", "/Products?sort=name")]
    [InlineData("https://evil.example/", "/")]
    [InlineData("//evil.example/", "/")]
    public async Task After_login_people_only_go_to_pages_of_this_shop(string returnUrl, string expected)
    {
        var page = await shop.NewVisitor().SubmitAsync("/login", new()
        {
            ["email"] = "john.doe@stylesphere.example", ["password"] = "demo-customer", ["returnUrl"] = returnUrl,
        });

        Assert.Equal(expected, page.Path);
    }

    [Fact]
    public async Task Too_many_login_attempts_are_refused()
    {
        var visitor = new Browser(shop.NewClientWithSettings(("LoginAttemptsPerMinute", "2")));
        var guess = new Dictionary<string, string> { ["email"] = "a@test.example", ["password"] = "guess" };

        await visitor.SubmitAsync("/login", guess);
        await visitor.SubmitAsync("/login", guess);
        var third = await visitor.SubmitAsync("/login", guess);

        Assert.Equal(HttpStatusCode.TooManyRequests, third.Status);
    }

    [Theory]
    [InlineData("not-an-email", "test-password", "test-password")]
    [InlineData("short@test.example", "12345", "12345")]
    [InlineData("mismatch@test.example", "test-password", "other-password")]
    [InlineData("JOHN.DOE@stylesphere.example", "test-password", "test-password")]
    public async Task Bad_registrations_are_refused(string email, string password, string confirm)
    {
        var before = await shop.QueryAsync(db => db.Users.CountAsync(u => u.Email == email));

        var page = await shop.NewVisitor().SubmitAsync("/Register", new()
        {
            ["name"] = "Someone", ["email"] = email, ["password"] = password, ["confirmPassword"] = confirm,
        });

        Assert.Equal("/Register", page.Path);
        Assert.Equal(before, await shop.QueryAsync(db => db.Users.CountAsync(u => u.Email == email)));
    }

    [Fact]
    public async Task A_name_longer_than_the_column_is_refused_politely()
    {
        var page = await shop.NewVisitor().SubmitAsync("/Register", new()
        {
            ["name"] = new string('x', 101), ["email"] = "long@test.example",
            ["password"] = "test-password", ["confirmPassword"] = "test-password",
        });

        Assert.Equal(HttpStatusCode.OK, page.Status);
        Assert.Equal("/Register", page.Path);
    }

    [Fact]
    public async Task Changing_the_password_needs_the_current_one_and_then_replaces_it()
    {
        var customer = await shop.NewCustomerAsync();
        Dictionary<string, string> Form(string old) => new()
        {
            ["oldPassword"] = old, ["newPassword"] = "new-password", ["confirmPassword"] = "new-password",
        };

        var refused = await customer.SubmitAsync("/ChangePassword", Form("wrong"));
        var changed = await customer.SubmitAsync("/ChangePassword", Form("test-password"));
        var login = await shop.NewVisitor().SubmitAsync("/login",
            new() { ["email"] = customer.Email, ["password"] = "new-password" });

        Assert.Contains("Current password is incorrect", refused.Text);
        Assert.Contains("Password changed successfully", changed.Text);
        Assert.Contains("Welcome, Test Customer", login.Text);
    }

    [Fact]
    public async Task Logging_out_ends_the_session()
    {
        var customer = await shop.NewCustomerAsync();

        await customer.SubmitAsync("/Products", new(), "/Logout");

        Assert.StartsWith("/login", (await customer.OpenAsync("/Orders")).Path);
    }

    [Fact]
    public async Task A_link_to_logout_does_not_log_anyone_out()
    {
        var customer = await shop.NewCustomerAsync();

        await customer.OpenAsync("/Logout");

        Assert.Equal("/Orders", (await customer.OpenAsync("/Orders")).Path);
    }

    [Fact]
    public async Task A_deleted_account_cannot_keep_using_its_session()
    {
        var customer = await shop.NewCustomerAsync();
        await shop.QueryAsync(db => db.Users.Where(u => u.Email == customer.Email).ExecuteDeleteAsync());

        Assert.StartsWith("/login", (await customer.AddToCartAsync(await shop.NewProductAsync())).Path);
    }
}
