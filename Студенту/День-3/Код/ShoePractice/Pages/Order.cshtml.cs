using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ShoePractice.Data;
using ShoePractice.Models;
using ShoePractice.Services;
namespace ShoePractice.Pages;
public class OrderModel : PageModel
{
    private readonly ShopDb db;
    private readonly Catalog catalog;
    public OrderModel(ShopDb db, Catalog catalog) { this.db = db; this.catalog = catalog; }
    public class OrderInput
    {
        public int StockItemId { get; set; }
        [Range(1, 1000, ErrorMessage = "Количество должно быть от 1 до 1000.")]
        public int Quantity { get; set; } = 1;
        public Guid Token { get; set; }
    }
    [BindProperty] public OrderInput Input { get; set; } = new();
    public StockItem Item { get; set; } = default!;
    public decimal UnitPrice { get; set; }
    public async Task<IActionResult> OnGetAsync(int stockId)
    {
        Input.StockItemId = stockId;
        Input.Token = Guid.NewGuid();
        if (!await LoadAsync(stockId)) return NotFound();
        return Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId)) return Forbid();
        if (!await LoadAsync(Input.StockItemId)) return NotFound();
        if (Input.Token == Guid.Empty) ModelState.AddModelError("", "Откройте форму заказа заново.");
        if (!ModelState.IsValid) return Page();
        if (await db.ShopOrders.AnyAsync(x => x.RequestId == Input.Token && x.AppUserId == userId))
            return RedirectToPage("/Index");
        await using var transaction = await db.Database.BeginTransactionAsync();
        var changed = await db.StockItems.Where(x => x.Id == Input.StockItemId && x.Quantity >= Input.Quantity)
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Quantity, x => x.Quantity - Input.Quantity));
        if (changed != 1)
        {
            ModelState.AddModelError("", "Такого количества нет. Уменьшите количество.");
            return Page();
        }
        db.ShopOrders.Add(new ShopOrder { AppUserId = userId, CreatedAt = DateTime.Now,
            RequestId = Input.Token, Lines = new() { new OrderLine {
                StockItemId = Item.Id, Quantity = Input.Quantity, UnitPrice = UnitPrice } } });
        try { await db.SaveChangesAsync(); await transaction.CommitAsync(); }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync();
            ModelState.AddModelError("", "Заказ не сохранён. Возможно, он уже был отправлен. Вернитесь в каталог.");
            return Page();
        }
        TempData["Message"] = "Заказ оформлен. Сумма: " + (UnitPrice * Input.Quantity).ToString("0.00") + " руб.";
        return RedirectToPage("/Index");
    }
    private async Task<bool> LoadAsync(int stockId)
    {
        var item = await db.StockItems.Include(x => x.Product).Include(x => x.ShoeSize)
            .AsNoTracking().FirstOrDefaultAsync(x => x.Id == stockId);
        if (item == null) return false;
        Item = item;
        UnitPrice = await catalog.PriceAsync(item.Product!, DateTime.Today);
        return true;
    }
}
