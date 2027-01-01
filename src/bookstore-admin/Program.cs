using Bookstore.Admin.Data;
using Bookstore.Admin.Data.Entities;
using Microsoft.EntityFrameworkCore;

const string connectionString =
    "Server=(localdb)\\MSSQLLocalDB;Database=Bookstore;Trusted_Connection=True;TrustServerCertificate=True";

var options = new DbContextOptionsBuilder<BookstoreContext>()
    .UseSqlServer(connectionString)
    .Options;

await using var db = new BookstoreContext(options);

while (true)
{
    Console.WriteLine("\nBookstore inventory");
    Console.WriteLine("1. View inventory");
    Console.WriteLine("2. Add books to a store");
    Console.WriteLine("3. Remove books from a store");
    Console.WriteLine("4. View inventory for one store");
    Console.WriteLine("5. View one book across all stores");
    Console.WriteLine("6. View low-stock books for a store");
    Console.WriteLine("7. View out-of-stock books for a store");
    Console.WriteLine("0. Exit");
    Console.Write("Choose an option: ");

    switch (Console.ReadLine())
    {
        case "1":
            await ListInventoryAsync(db);
            break;
        case "4":
            await ListStoreInventoryAsync(db);
            break;
        case "5":
            await ListBookAcrossStoresAsync(db);
            break;
        case "6":
            await ListLowStockBooksAsync(db);
            break;
        case "7":
            await ListOutOfStockBooksAsync(db);
            break;
        case "2":
            await AddStockAsync(db);
            break;
        case "3":
            await RemoveStockAsync(db);
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Choose 1, 2, 3, 4, 5, 6, 7, or 0.");
            break;
    }
}

static async Task ListInventoryAsync(BookstoreContext db)
{
    var stores = await db.Stores
        .AsNoTracking()
        .Include(store => store.Inventory)
        .ThenInclude(item => item.Book)
        .OrderBy(store => store.Name)
        .ToListAsync();

    foreach (var store in stores)
    {
        Console.WriteLine($"\n{store.Name} — {store.City}");
        PrintInventorySummary(store.Inventory);

        if (store.Inventory.Count == 0)
        {
            Console.WriteLine("  No inventory records.");
            continue;
        }

        foreach (var item in store.Inventory.OrderBy(item => item.Book.Title))
        {
            Console.WriteLine($"  {FormatBookStock(item.Book, item.Quantity)}");
        }
    }
}

static async Task ListStoreInventoryAsync(BookstoreContext db)
{
    var store = await ChooseStoreAsync(db);
    if (store is null)
        return;

    var inventory = await db.Inventory
        .AsNoTracking()
        .Where(item => item.StoreId == store.Id)
        .Include(item => item.Book)
        .OrderBy(item => item.Book.Title)
        .ToListAsync();

    Console.WriteLine($"\n{store.Name} — {store.City}");
    PrintInventorySummary(inventory);
    if (inventory.Count == 0)
    {
        Console.WriteLine("  No inventory records.");
        return;
    }

    foreach (var item in inventory)
        Console.WriteLine($"  {FormatBookStock(item.Book, item.Quantity)}");
}

static string FormatBookStock(Book book, int quantity)
{
    var value = book.Price * quantity;
    return $"{book.Title} ({book.Isbn13}): {quantity} in stock; value {value:N2}";
}

static void PrintInventorySummary(IEnumerable<InventoryItem> inventory)
{
    var titleCount = inventory.Count(item => item.Quantity > 0);
    var copyCount = inventory.Sum(item => item.Quantity);
    var inventoryValue = inventory.Sum(item => item.Quantity * item.Book.Price);
    Console.WriteLine($"  {titleCount} titles in stock; {copyCount} copies total.");
    Console.WriteLine($"  Total stock value: {inventoryValue:N2}");
}

static async Task ListBookAcrossStoresAsync(BookstoreContext db)
{
    var book = await ChooseBookAsync(db);
    if (book is null)
        return;

    var stores = await db.Stores
        .AsNoTracking()
        .OrderBy(store => store.Name)
        .ToListAsync();

    var stockByStore = await db.Inventory
        .AsNoTracking()
        .Where(item => item.Isbn13 == book.Isbn13)
        .ToDictionaryAsync(item => item.StoreId, item => item.Quantity);

    Console.WriteLine($"\n'{book.Title}' ({book.Isbn13}) by store:");
    foreach (var store in stores)
    {
        var quantity = stockByStore.GetValueOrDefault(store.Id);
        var value = quantity * book.Price;
        Console.WriteLine($"  {store.Name} — {quantity} in stock; value {value:N2}");
    }
}

static async Task ListLowStockBooksAsync(BookstoreContext db)
{
    var store = await ChooseStoreAsync(db);
    if (store is null)
        return;

    var threshold = ReadNonNegativeQuantity("Show books with stock at or below how many copies? (blank to cancel): ");
    if (threshold is null)
        return;

    var books = await db.Books
        .AsNoTracking()
        .OrderBy(book => book.Title)
        .ToListAsync();

    var stockByBook = await db.Inventory
        .AsNoTracking()
        .Where(item => item.StoreId == store.Id)
        .ToDictionaryAsync(item => item.Isbn13, item => item.Quantity);

    var lowStockBooks = books
        .Where(book => stockByBook.GetValueOrDefault(book.Isbn13) <= threshold.Value)
        .OrderBy(book => stockByBook.GetValueOrDefault(book.Isbn13))
        .ThenBy(book => book.Title)
        .ToList();

    if (lowStockBooks.Count == 0)
    {
        Console.WriteLine($"No books at {store.Name} have {threshold} or fewer copies.");
        return;
    }

    Console.WriteLine($"\nBooks at or below {threshold} copies at {store.Name}:");
    foreach (var book in lowStockBooks)
    {
        var quantity = stockByBook.GetValueOrDefault(book.Isbn13);
        Console.WriteLine($"  {FormatBookStock(book, quantity)}");
    }
}

static async Task ListOutOfStockBooksAsync(BookstoreContext db)
{
    var store = await ChooseStoreAsync(db);
    if (store is null)
        return;

    var books = await db.Books
        .AsNoTracking()
        .OrderBy(book => book.Title)
        .ToListAsync();

    var stockedIsbns = await db.Inventory
        .AsNoTracking()
        .Where(item => item.StoreId == store.Id && item.Quantity > 0)
        .Select(item => item.Isbn13)
        .ToHashSetAsync();

    var outOfStockBooks = books
        .Where(book => !stockedIsbns.Contains(book.Isbn13))
        .ToList();

    if (outOfStockBooks.Count == 0)
    {
        Console.WriteLine($"No books are out of stock at {store.Name}.");
        return;
    }

    Console.WriteLine($"\n{outOfStockBooks.Count} titles out of stock at {store.Name}:");
    foreach (var book in outOfStockBooks)
        Console.WriteLine($"  {book.Title} ({book.Isbn13})");
}

static async Task AddStockAsync(BookstoreContext db)
{
    var store = await ChooseStoreAsync(db);
    if (store is null)
        return;

    var book = await ChooseBookAsync(db);
    if (book is null)
        return;

    var quantity = ReadPositiveQuantity("How many copies should be added? (0 to cancel): ");
    if (quantity is null)
        return;

    var item = await db.Inventory.SingleOrDefaultAsync(item =>
        item.StoreId == store.Id && item.Isbn13 == book.Isbn13);
    var currentQuantity = item?.Quantity ?? 0;
    var newQuantity = currentQuantity + quantity.Value;

    Console.WriteLine("\nAddition summary:");
    Console.WriteLine($"  Store: {store.Name}");
    Console.WriteLine($"  Book: {book.Title} ({book.Isbn13})");
    Console.WriteLine($"  Current stock: {currentQuantity}");
    Console.WriteLine($"  Copies to add: {quantity.Value}");
    Console.WriteLine($"  New total: {newQuantity}");
    if (!Confirm("Proceed with this addition? (y/n): "))
    {
        Console.WriteLine("No changes were made.");
        return;
    }

    if (item is null)
    {
        db.Inventory.Add(new InventoryItem
        {
            StoreId = store.Id,
            Isbn13 = book.Isbn13,
            Quantity = quantity.Value
        });
    }
    else
    {
        item.Quantity = newQuantity;
    }

    await db.SaveChangesAsync();
    Console.WriteLine($"Added {quantity} copies of '{book.Title}' to {store.Name}. {newQuantity} total in stock.");
}

static async Task RemoveStockAsync(BookstoreContext db)
{
    var store = await ChooseStoreAsync(db);
    if (store is null)
        return;

    var inventory = await db.Inventory
        .Where(item => item.StoreId == store.Id && item.Quantity > 0)
        .Include(item => item.Book)
        .OrderBy(item => item.Book.Title)
        .ToListAsync();

    if (inventory.Count == 0)
    {
        Console.WriteLine($"{store.Name} has no books in stock to remove.");
        return;
    }

    Console.WriteLine($"Books in stock at {store.Name}:");
    for (var index = 0; index < inventory.Count; index++)
    {
        var item = inventory[index];
        Console.WriteLine($"{index + 1}. {item.Book.Title} ({item.Isbn13}) — {item.Quantity} in stock");
    }

    var selectedIndex = ReadSelection(inventory.Count, "Choose a book (0 to cancel): ");
    if (selectedIndex is null)
        return;

    var selectedItem = inventory[selectedIndex.Value];
    var quantity = ReadPositiveQuantity($"How many copies should be removed? (max {selectedItem.Quantity}, 0 to cancel): ");
    if (quantity is null)
        return;

    if (quantity.Value > selectedItem.Quantity)
    {
        Console.WriteLine("There are not that many copies in stock. No changes were made.");
        return;
    }

    var removesAllStock = quantity.Value == selectedItem.Quantity;
    var remainingQuantity = selectedItem.Quantity - quantity.Value;
    Console.WriteLine("\nRemoval summary:");
    Console.WriteLine($"  Store: {store.Name}");
    Console.WriteLine($"  Book: {selectedItem.Book.Title} ({selectedItem.Isbn13})");
    Console.WriteLine($"  Current stock: {selectedItem.Quantity}");
    Console.WriteLine($"  Copies to remove: {quantity.Value}");
    Console.WriteLine($"  Remaining stock: {remainingQuantity}");
    if (removesAllStock)
        Console.WriteLine("  The inventory record will be deleted.");

    if (!Confirm("Proceed with this removal? (y/n): "))
    {
        Console.WriteLine("No changes were made.");
        return;
    }

    if (removesAllStock)
    {
        db.Inventory.Remove(selectedItem);
    }
    else
    {
        selectedItem.Quantity -= quantity.Value;
    }

    await db.SaveChangesAsync();
    if (removesAllStock)
    {
        Console.WriteLine($"Removed all copies of '{selectedItem.Book.Title}' from {store.Name}; its inventory record was deleted.");
    }
    else
    {
        Console.WriteLine($"Removed {quantity} copies of '{selectedItem.Book.Title}' from {store.Name}. {selectedItem.Quantity} remain.");
    }
}

static async Task<Store?> ChooseStoreAsync(BookstoreContext db)
{
    Console.Write("Search store name or city (leave blank to show all): ");
    var searchTerm = Console.ReadLine()?.Trim();

    var query = db.Stores.AsNoTracking();
    if (!string.IsNullOrWhiteSpace(searchTerm))
    {
        query = query.Where(store =>
            store.Name.Contains(searchTerm) || store.City.Contains(searchTerm));
    }

    var stores = await query.OrderBy(store => store.Name).ToListAsync();
    if (stores.Count == 0)
    {
        Console.WriteLine(string.IsNullOrWhiteSpace(searchTerm)
            ? "No stores are available."
            : "No stores match that name or city.");
        return null;
    }

    Console.WriteLine(string.IsNullOrWhiteSpace(searchTerm) ? "Stores:" : "Matching stores:");
    for (var index = 0; index < stores.Count; index++)
        Console.WriteLine($"{index + 1}. {stores[index].Name} — {stores[index].City}");

    var selectedIndex = ReadSelection(stores.Count, "Choose a store (0 to cancel): ");
    return selectedIndex is null ? null : stores[selectedIndex.Value];
}

static async Task<Book?> ChooseBookAsync(BookstoreContext db)
{
    Console.Write("Search title or ISBN (leave blank to show all): ");
    var searchTerm = Console.ReadLine()?.Trim();

    var query = db.Books.AsNoTracking();
    if (!string.IsNullOrWhiteSpace(searchTerm))
    {
        query = query.Where(book =>
            book.Title.Contains(searchTerm) || book.Isbn13.Contains(searchTerm));
    }

    var books = await query.OrderBy(book => book.Title).ToListAsync();
    if (books.Count == 0)
    {
        Console.WriteLine(string.IsNullOrWhiteSpace(searchTerm)
            ? "No books are available in the catalog."
            : "No books match that title or ISBN.");
        return null;
    }

    Console.WriteLine(string.IsNullOrWhiteSpace(searchTerm) ? "Catalog:" : "Matching books:");
    for (var index = 0; index < books.Count; index++)
        Console.WriteLine($"{index + 1}. {books[index].Title} ({books[index].Isbn13})");

    var selectedIndex = ReadSelection(books.Count, "Choose a book (0 to cancel): ");
    return selectedIndex is null ? null : books[selectedIndex.Value];
}

static int? ReadSelection(int count, string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var input = Console.ReadLine();
        if (input is null)
            return null;

        if (int.TryParse(input, out var selection))
        {
            if (selection == 0)
                return null;

            if (selection >= 1 && selection <= count)
                return selection - 1;
        }

        Console.WriteLine($"Enter a number from 1 to {count}, or 0 to cancel.");
    }
}

static int? ReadPositiveQuantity(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var input = Console.ReadLine();
        if (input is null)
            return null;

        if (int.TryParse(input, out var quantity))
        {
            if (quantity == 0)
                return null;

            if (quantity > 0)
                return quantity;
        }

        Console.WriteLine("Enter a whole number greater than zero, or 0 to cancel.");
    }
}

static int? ReadNonNegativeQuantity(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
            return null;

        if (int.TryParse(input, out var quantity) && quantity >= 0)
            return quantity;

        Console.WriteLine("Enter zero or a whole number greater than zero.");
    }
}

static bool Confirm(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var input = Console.ReadLine();
        if (input is null)
            return false;

        if (string.Equals(input.Trim(), "y", StringComparison.OrdinalIgnoreCase))
            return true;

        if (string.Equals(input.Trim(), "n", StringComparison.OrdinalIgnoreCase))
            return false;

        Console.WriteLine("Enter y or n.");
    }
}
