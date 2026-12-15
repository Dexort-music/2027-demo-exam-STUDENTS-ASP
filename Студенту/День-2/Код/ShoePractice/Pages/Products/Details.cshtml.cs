using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ShoePractice.Data;
using ShoePractice.Models;
namespace ShoePractice.Pages.Products;
public class DetailsModel : PageModel
{
    private readonly ShopDb db;
    public DetailsModel(ShopDb db) { this.db = db; }
    public Product Product { get; set; } = default!;
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var product = await db.Products.Include(x => x.Category)
            .Include(x => x.StockItems).ThenInclude(x => x.ShoeSize)
            .AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (product == null) return NotFound();
        Product = product;
        return Page();
    }
}
