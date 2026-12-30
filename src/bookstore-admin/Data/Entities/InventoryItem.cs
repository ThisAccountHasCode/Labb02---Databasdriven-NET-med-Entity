namespace Bookstore.Admin.Data.Entities;

public sealed class InventoryItem
{
    public int StoreId { get; set; }
    public string Isbn13 { get; set; } = "";
    public int Quantity { get; set; }

    public Store Store { get; set; } = null!;
    public Book Book { get; set; } = null!;
}
