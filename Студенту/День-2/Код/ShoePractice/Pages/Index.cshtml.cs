using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ShoePractice.Data;
using ShoePractice.Models;
namespace ShoePractice.Pages;
public class IndexModel : PageModel
{
    private readonly ShopDb db;
    public IndexModel(ShopDb db) { this.db = db; }
    public List<Product> Products { get; set; } = new();
    public async Task OnGetAsync()
    {
        Products = await db.Products.Include(x => x.Category).Include(x => x.StockItems)
            .OrderBy(x => x.Id).AsNoTracking().ToListAsync();
    }
}
