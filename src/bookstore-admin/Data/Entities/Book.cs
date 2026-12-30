namespace Bookstore.Admin.Data.Entities;

public sealed class Book
{
    public string Isbn13 { get; set; } = "";
    public string Title { get; set; } = "";
    public string Language { get; set; } = "";
    public decimal Price { get; set; }
    public DateTime PublicationDate { get; set; }

    public ICollection<InventoryItem> Inventory { get; set; } = new List<InventoryItem>();
}
