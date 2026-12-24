using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace StyleSphere.Tests;

[Collection(ShopCollection.Name)]
public class DatabaseTests(ShopFixture shop)
{
    public static TheoryData<int> QueryNumbers =>
        new(Enumerable.Range(0, ShopFixture.ReadBatches("03_queries.sql").Count()));

    [Theory]
    [MemberData(nameof(QueryNumbers))]
    public async Task Every_query_in_the_queries_file_returns_rows(int number)
    {
        await using var connection = new SqlConnection(shop.ConnectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(ShopFixture.ReadBatches("03_queries.sql").ElementAt(number), connection);
        await using var reader = await command.ExecuteReaderAsync();

        Assert.True(await reader.ReadAsync());
    }

    [Theory]
    [InlineData("UPDATE Product SET Stock = -1 WHERE ProductID = 1")]
    [InlineData("UPDATE [Order] SET Status = 'Lost' WHERE OrderID = 1")]
    [InlineData("INSERT INTO Cart (UserID) VALUES (2)")]
    [InlineData("INSERT INTO CartItem (CartID, ProductID, Quantity) VALUES (1, 13, 1)")]
    [InlineData("INSERT INTO [User] (Name, Email, Password) VALUES ('x', 'John.Doe@stylesphere.example', 'x')")]
    [InlineData("INSERT INTO Review (UserID, ProductID, Rating) VALUES (2, 1, 6)")]
    [InlineData("DELETE FROM Category WHERE CategoryID = 1")]
    public async Task The_database_itself_refuses_bad_data(string sql)
    {
        await Assert.ThrowsAsync<SqlException>(() => ShopFixture.ExecuteAsync(shop.ConnectionString, sql));
    }

    [Fact]
    public async Task Demo_order_totals_are_the_items_plus_tax()
    {
        var wrong = await shop.QueryAsync(db => db.Orders.Where(o => o.OrderID <= 40)
            .Select(o => new { o.TotalAmount, Subtotal = o.OrderItems.Sum(i => i.Quantity * i.Price) })
            .Where(o => o.TotalAmount != o.Subtotal + Math.Round(o.Subtotal * 0.14m, 2)).CountAsync());

        Assert.Equal(0, wrong);
    }

    [Fact]
    public async Task Demo_reviews_come_from_customers_who_received_the_product()
    {
        var strangers = await shop.QueryAsync(db => db.Reviews.Where(r => r.UserID <= 15 && !db.OrderItems.Any(i =>
            i.ProductID == r.ProductID && i.Order!.UserID == r.UserID && i.Order.Status == "Completed")).CountAsync());

        Assert.Equal(0, strangers);
    }
}
