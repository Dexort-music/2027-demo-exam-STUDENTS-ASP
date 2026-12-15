using Microsoft.EntityFrameworkCore;
using ShoePractice.Data;
using ShoePractice.Models;
namespace ShoePractice.Services;
public record ProductCard(Product Product, decimal Price, int Quantity);
public class Catalog
{
    private readonly ShopDb db;
    public Catalog(ShopDb db) { this.db = db; }
    public async Task<decimal> PriceAsync(Product product, DateTime date)
    {
        var end = new DateTime(date.Year, date.Month, 1);
        var start = end.AddMonths(-1);
        var ordered = await db.OrderLines.AnyAsync(x => x.StockItem!.ProductId == product.Id
            && x.ShopOrder!.CreatedAt >= start && x.ShopOrder.CreatedAt < end);
        return PriceRules.Calculate(product.Price, ordered);
    }
    public async Task<List<ProductCard>> ListAsync(string? search, int? categoryId, string? sort)
    {
        var products = await db.Products.Include(x => x.Category).Include(x => x.StockItems)
            .ThenInclude(x => x.ShoeSize).AsNoTracking().ToListAsync();
        // Учебный каталог небольшой: такой поиск корректно работает с кириллицей.
        IEnumerable<Product> query = products;
        if (categoryId.HasValue) query = query.Where(x => x.CategoryId == categoryId);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Name.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase)
                || x.Description.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase));
        var cards = new List<ProductCard>();
        foreach (var product in query)
            cards.Add(new ProductCard(product, await PriceAsync(product, DateTime.Today), product.StockItems.Sum(x => x.Quantity)));
        return sort == "desc" ? cards.OrderByDescending(x => x.Price).ThenBy(x => x.Product.Id).ToList()
            : cards.OrderBy(x => x.Price).ThenBy(x => x.Product.Id).ToList();
    }
}
