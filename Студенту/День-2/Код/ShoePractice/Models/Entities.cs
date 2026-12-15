namespace ShoePractice.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Manufacturer { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public List<StockItem> StockItems { get; set; } = new();
}

public class ShoeSize
{
    public int Id { get; set; }
    public string Label { get; set; } = "";
}

public class StockItem
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public int ShoeSizeId { get; set; }
    public ShoeSize? ShoeSize { get; set; }
    public int Quantity { get; set; }
}
