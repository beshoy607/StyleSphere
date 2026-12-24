using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StyleSphere.Data;

namespace StyleSphere.Tests;

[CollectionDefinition(Name)]
public class ShopCollection : ICollectionFixture<ShopFixture>
{
    public const string Name = "shop";
}

// Builds a throwaway SQL Server database from the scripts in /database, so the
// tests check the real schema and the demo data as well as the web pages.
public sealed class ShopFixture : IAsyncLifetime
{
    private const string ServerSetting = "STYLESPHERE_TEST_SERVER";
    private const string LocalServer = @"Server=(localdb)\MSSQLLocalDB;Integrated Security=True;TrustServerCertificate=True";

    private readonly string _databaseName = $"StyleSphereTest_{Guid.NewGuid():N}";
    private readonly string _server = Environment.GetEnvironmentVariable(ServerSetting) ?? LocalServer;
    private WebApplicationFactory<AppDbContext>? _app;

    public string ConnectionString =>
        new SqlConnectionStringBuilder(_server) { InitialCatalog = _databaseName }.ConnectionString;

    public async Task InitializeAsync()
    {
        await ExecuteAsync(_server, $"CREATE DATABASE [{_databaseName}]");
        await RunScriptAsync("01_schema.sql");
        await RunScriptAsync("02_seed.sql");

        _app = new WebApplicationFactory<AppDbContext>().WithWebHostBuilder(host =>
        {
            host.UseSetting("ConnectionStrings:DefaultConnection", ConnectionString);
            host.UseSetting("LoginAttemptsPerMinute", "100000");
            host.UseEnvironment("Production");
        });
    }

    public async Task DisposeAsync()
    {
        if (_app is not null) await _app.DisposeAsync();
        SqlConnection.ClearAllPools();
        await ExecuteAsync(_server,
            $"ALTER DATABASE [{_databaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{_databaseName}]");
    }

    public Browser NewVisitor() => new(_app!.CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost"),
    }));

    public HttpClient NewClientWithSettings(params (string Key, string Value)[] settings) =>
        _app!.WithWebHostBuilder(host =>
        {
            foreach (var (key, value) in settings) host.UseSetting(key, value);
        }).CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });

    public async Task<Browser> NewCustomerAsync()
    {
        var visitor = NewVisitor();
        var email = $"{Guid.NewGuid():N}@test.example";
        await visitor.SubmitAsync("/Register", new()
        {
            ["name"] = "Test Customer", ["email"] = email,
            ["password"] = "test-password", ["confirmPassword"] = "test-password",
        });
        visitor.Email = email;
        return visitor;
    }

    public async Task<Browser> NewAdminAsync()
    {
        var admin = NewVisitor();
        await admin.SubmitAsync("/login", new()
        {
            ["email"] = "admin@stylesphere.example", ["password"] = "demo-admin",
        });
        return admin;
    }

    public async Task<T> QueryAsync<T>(Func<AppDbContext, Task<T>> query)
    {
        using var scope = _app!.Services.CreateScope();
        return await query(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    public Task<int> ProductIdAsync(string name) =>
        QueryAsync(db => db.Products.Where(p => p.Name == name).Select(p => p.ProductID).SingleAsync());

    // A product of its own, so tests that change stock do not disturb each other.
    public async Task<int> NewProductAsync(decimal price = 10m, int stock = 5) => await QueryAsync(async db =>
    {
        var product = new Models.Product
        {
            Name = $"Test product {Guid.NewGuid():N}", Price = price, Stock = stock, CategoryID = 1,
        };
        db.Products.Add(product);
        await db.SaveChangesAsync();
        return product.ProductID;
    });

    public static IEnumerable<string> ReadBatches(string scriptName)
    {
        var script = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "database", scriptName));
        return Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline).Where(batch => batch.Trim().Length > 0);
    }

    private async Task RunScriptAsync(string scriptName)
    {
        foreach (var batch in ReadBatches(scriptName)) await ExecuteAsync(ConnectionString, batch);
    }

    public static async Task ExecuteAsync(string connectionString, string sql)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }
}
