namespace Store.Entities;

public class Product
{
    public int ProductId { get; set; }
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string SKU { get; set; }

    public bool IsDeleted { get; set; }
}
