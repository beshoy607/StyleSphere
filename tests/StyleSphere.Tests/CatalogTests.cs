using System.Net;
using Microsoft.EntityFrameworkCore;

namespace StyleSphere.Tests;

[Collection(ShopCollection.Name)]
public class CatalogTests(ShopFixture shop)
{
    [Fact]
    public async Task Search_finds_products_by_name_or_description()
    {
        var visitor = shop.NewVisitor();

        var byName = await visitor.OpenAsync("/Products?search=cardigan");
        var byDescription = await visitor.OpenAsync("/Products?search=touchscreen");

        Assert.Contains("Knitted Cardigan", byName.Text);
        Assert.DoesNotContain("Leather Wallet", byName.Text);
        Assert.Contains("Wool Gloves", byDescription.Text);
    }

    [Theory]
    [InlineData("%")]
    [InlineData("' OR 1=1 --")]
    [InlineData("<script>alert(1)</script>")]
    public async Task Special_characters_in_a_search_are_plain_text(string search)
    {
        var response = await shop.NewVisitor().OpenAsync("/Products?search=" + Uri.EscapeDataString(search));

        Assert.Equal(HttpStatusCode.OK, response.Status);
        Assert.Contains("No products match", response.Text);
    }

    [Fact]
    public async Task Products_can_be_sorted_by_price_inside_a_category()
    {
        var page = await shop.NewVisitor().OpenAsync("/Products?categoryId=3&sort=price-desc");

        Assert.True(page.Text.IndexOf("Rain Jacket") < page.Text.IndexOf("Dinosaur T-Shirt"));
        Assert.DoesNotContain("White Sneakers", page.Text);
    }

    [Fact]
    public async Task Long_lists_are_split_into_pages()
    {
        var visitor = shop.NewVisitor();

        var first = await visitor.OpenAsync("/Products?sort=name");
        var second = await visitor.OpenAsync("/Products?sort=name&pageNumber=2");

        Assert.Contains("Ankle Boots", first.Text);
        Assert.DoesNotContain("Ankle Boots", second.Text);
        Assert.Contains("Page 2 of", second.Text);
    }

    [Fact]
    public async Task The_product_page_shows_the_average_rating()
    {
        var id = await shop.ProductIdAsync("White Blouse");

        Assert.Contains("4.0 / 5", (await shop.NewVisitor().OpenAsync($"/details/{id}")).Text);
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/Products")]
    [InlineData("/login")]
    [InlineData("/Register")]
    public async Task Public_pages_open(string path)
    {
        Assert.Equal(HttpStatusCode.OK, (await shop.NewVisitor().OpenAsync(path)).Status);
    }

    [Fact]
    public async Task An_unknown_product_is_not_found()
    {
        Assert.Equal(HttpStatusCode.NotFound, (await shop.NewVisitor().OpenAsync("/details/999999")).Status);
    }

    [Fact]
    public async Task Only_a_customer_who_received_the_product_can_review_it()
    {
        var customer = await shop.NewCustomerAsync();
        var product = await shop.NewProductAsync();
        var review = new Dictionary<string, string>
        {
            ["productId"] = product.ToString(), ["rating"] = "4", ["comment"] = "Good cut",
        };
        Task<PageResult> Send() => customer.SubmitAsync("/Products", review, $"/AddReview?productId={product}");

        await Send();
        var before = await shop.QueryAsync(db => db.Reviews.CountAsync(r => r.ProductID == product));
        await customer.AddToCartAsync(product);
        await customer.PlaceOrderAsync();
        await shop.QueryAsync(db => db.Orders.Where(o => o.User!.Email == customer.Email)
            .ExecuteUpdateAsync(set => set.SetProperty(o => o.Status, "Completed")));
        var added = await Send();
        review["comment"] = "Still good";
        var edited = await Send();

        Assert.Equal(0, before);
        Assert.Contains("Good cut", added.Text);
        Assert.Contains("Still good", edited.Text);
        Assert.Equal(1, await shop.QueryAsync(db => db.Reviews.CountAsync(r => r.ProductID == product)));
    }
}
