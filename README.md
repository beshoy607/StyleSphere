# StyleSphere

A small clothing shop on SQL Server: customers search, fill a cart, order and review; admins manage the catalogue, ship orders and read sales reports. Built with ASP.NET Core Razor Pages and Entity Framework Core for a university database course.

## The database

Eleven tables: `User`, `Category`, `Product`, `Cart`, `CartItem`, `Order`, `OrderItem`, `Payment`, `Shipper`, `Shipment`, `Review`.

| File | What it holds |
|---|---|
| [`database/01_schema.sql`](database/01_schema.sql) | Tables, keys, `CHECK` and `UNIQUE` rules, indexes |
| [`database/02_seed.sql`](database/02_seed.sql) | Invented demo data: 40 products, 40 orders, 42 reviews |
| [`database/03_queries.sql`](database/03_queries.sql) | Twelve questions about the shop, answered in SQL: joins, grouping, CTEs, `RANK`, `LAG`, running totals |

The rules live in the database as well as in the app. Stock cannot go below zero, a customer has one cart and writes one review per product, and a category with products cannot be deleted, whoever is asking.

## Run it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download) and SQL Server LocalDB, which comes with Visual Studio.

```
git clone https://github.com/beshoy607/StyleSphere.git
cd StyleSphere
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "CREATE DATABASE StyleSphereShop"
sqlcmd -S "(localdb)\MSSQLLocalDB" -d StyleSphereShop -i database/01_schema.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -d StyleSphereShop -i database/02_seed.sql
dotnet run --project src/StyleSphere --launch-profile http
```

Then open http://localhost:5245. The demo accounts are listed at the top of `02_seed.sql`. For another server, change the connection string in `src/StyleSphere/appsettings.json`.

## How checkout works

`OrderService.PlaceAsync` does everything in one transaction, so an order is saved completely or not at all.

1. It empties the cart first. A second click on the button waits for that and then finds nothing to order.
2. For each product it runs one `UPDATE` that takes the stock only if enough is left. Two customers cannot both buy the last item.
3. It saves the order, its items with today's price, the payment and the shipment.

If any step fails, the cart and the stock go back to how they were.

## Tests

```
dotnet test
```

The tests create a temporary database from the scripts, use the site the way a browser does, and delete the database afterwards. They include six customers ordering the last item at the same moment.

## Known limitations

- Payments are simulated. The shop never asks for a card number.
- Sessions are kept in memory, so everyone is logged out when the app restarts.
- When an admin saves a product, the stock on the form replaces the current one, even if something was sold in between.
- The demo products have no pictures; an admin can upload them.

## Who made it

A team of three students at Zewail City built the first version in fall 2025. Beshoy Nader led the team and worked on the home page, the catalogue, the product pages, the reviews and the design.

The code was revised in December 2026 with the help of an AI assistant. That revision closed the admin pages to visitors, replaced plain-text passwords with hashes, added tax to the saved order, and added order management, search, the SQL questions and the tests.
