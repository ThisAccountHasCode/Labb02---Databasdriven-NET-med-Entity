using Bookstore.Admin.Data;
using Microsoft.EntityFrameworkCore;

const string connectionString =
    "Server=(localdb)\\MSSQLLocalDB;Database=Bookstore_Labb1;Trusted_Connection=True;TrustServerCertificate=True";

var options = new DbContextOptionsBuilder<BookstoreContext>()
    .UseSqlServer(connectionString)
    .Options;

await using var db = new BookstoreContext(options);

var stores = await db.Stores
    .AsNoTracking()
    .Include(store => store.Inventory)
    .ThenInclude(item => item.Book)
    .OrderBy(store => store.Name)
    .ToListAsync();

foreach (var store in stores)
{
    Console.WriteLine($"\n{store.Name} — {store.City}");

    if (store.Inventory.Count == 0)
    {
        Console.WriteLine("  No inventory records.");
        continue;
    }

    foreach (var item in store.Inventory.OrderBy(item => item.Book.Title))
    {
        Console.WriteLine($"  {item.Book.Title} ({item.Isbn13}): {item.Quantity} in stock");
    }
}
