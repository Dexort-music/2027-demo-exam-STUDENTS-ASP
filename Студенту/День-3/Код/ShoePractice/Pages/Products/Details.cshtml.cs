using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ShoePractice.Data;
using ShoePractice.Models;
using ShoePractice.Services;
namespace ShoePractice.Pages.Products;
public class DetailsModel : PageModel
{
    private readonly ShopDb db;
    private readonly Catalog catalog;
    public decimal CurrentPrice { get; set; }
    public DetailsModel(ShopDb db, Catalog catalog) { this.db = db; this.catalog = catalog; }
    public Product Product { get; set; } = default!;
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var product = await db.Products.Include(x => x.Category)
            .Include(x => x.StockItems).ThenInclude(x => x.ShoeSize)
            .AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (product == null) return NotFound();
        Product = product;
        CurrentPrice = await catalog.PriceAsync(product, DateTime.Today);
        return Page();
    }
}
