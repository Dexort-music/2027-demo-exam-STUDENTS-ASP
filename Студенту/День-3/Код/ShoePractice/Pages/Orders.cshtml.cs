using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ShoePractice.Data;
using ShoePractice.Models;
namespace ShoePractice.Pages;
public class OrdersModel : PageModel
{
    private readonly ShopDb db;
    public OrdersModel(ShopDb db) { this.db = db; }
    public List<ShopOrder> Orders { get; set; } = new();
    public async Task OnGetAsync()
    {
        Orders = await db.ShopOrders.Include(x => x.AppUser).Include(x => x.Lines)
            .ThenInclude(x => x.StockItem).ThenInclude(x => x!.Product)
            .Include(x => x.Lines).ThenInclude(x => x.StockItem).ThenInclude(x => x!.ShoeSize)
            .OrderByDescending(x => x.CreatedAt).AsNoTracking().ToListAsync();
    }
}
