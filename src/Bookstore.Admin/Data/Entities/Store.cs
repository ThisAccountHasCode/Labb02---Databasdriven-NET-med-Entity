namespace Bookstore.Admin.Data.Entities;

public sealed class Store
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public string PostalCode { get; set; } = "";
    public string City { get; set; } = "";

    public ICollection<InventoryItem> Inventory { get; set; } = new List<InventoryItem>();
}
