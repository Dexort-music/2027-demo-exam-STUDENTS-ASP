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


public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}
public class AppUser
{
    public int Id { get; set; }
    public string Login { get; set; } = "";
    public string FullName { get; set; } = "";
    public int RoleId { get; set; }
    public Role? Role { get; set; }
}
public class ShopOrder
{
    public int Id { get; set; }
    public int AppUserId { get; set; }
    public AppUser? AppUser { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid RequestId { get; set; }
    public List<OrderLine> Lines { get; set; } = new();
}
public class OrderLine
{
    public int Id { get; set; }
    public int ShopOrderId { get; set; }
    public ShopOrder? ShopOrder { get; set; }
    public int StockItemId { get; set; }
    public StockItem? StockItem { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
