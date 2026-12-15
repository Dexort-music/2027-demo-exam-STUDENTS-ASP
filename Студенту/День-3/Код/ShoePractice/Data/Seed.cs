using Microsoft.EntityFrameworkCore;
using ShoePractice.Models;
namespace ShoePractice.Data;
public static class Seed
{
    public static async Task ApplyAsync(ShopDb db)
    {

        if (!await db.Products.AnyAsync() && !await db.Categories.AnyAsync())
        {
            var child = new Category { Name = "Детская обувь" };
            var women = new Category { Name = "Женская обувь" };
            var men = new Category { Name = "Мужская обувь" };
            var sizes = new[] { "20", "21", "36", "37", "40", "41" }
                .Select(x => new ShoeSize { Label = x }).ToArray();
            db.ShoeSizes.AddRange(sizes);
            db.Products.AddRange(
                new Product { Name = "Кроссовки детские Звёздочка", Manufacturer = "Малыш-Спорт",
                    Description = "Лёгкие кроссовки из экокожи", Price = 2190, Category = child,
                    StockItems = new() {
                        new StockItem { ShoeSize = sizes[0], Quantity = 2 },
                        new StockItem { ShoeSize = sizes[1], Quantity = 4 } } },
                new Product { Name = "Сапоги зимние", Manufacturer = "Барбари",
                    Description = "Зимние сапоги из натуральной кожи", Price = 25000, Category = women,
                    StockItems = new() {
                        new StockItem { ShoeSize = sizes[2], Quantity = 1 },
                        new StockItem { ShoeSize = sizes[3], Quantity = 0 } } },
                new Product { Name = "Кроссовки для бега Драйв", Manufacturer = "Азимут",
                    Description = "Кроссовки для бега", Price = 6550, Category = men,
                    StockItems = new() {
                        new StockItem { ShoeSize = sizes[4], Quantity = 5 },
                        new StockItem { ShoeSize = sizes[5], Quantity = 1 } } });
            await db.SaveChangesAsync();
        }

        if (!await db.AppUsers.AnyAsync())
        {
            var student = new AppUser { Login = "student", FullName = "Анна Учебная",
                Role = new Role { Name = "Покупатель" } };
            db.AppUsers.AddRange(student,
                new AppUser { Login = "manager", FullName = "Михаил Менеджер", Role = new Role { Name = "Менеджер" } },
                new AppUser { Login = "admin", FullName = "Алексей Администратор", Role = new Role { Name = "Администратор" } });
            var item = await db.StockItems.OrderBy(x => x.Id).FirstOrDefaultAsync();
            if (item != null)
            {
                var price = await db.Products.Where(x => x.Id == item.ProductId).Select(x => x.Price).FirstAsync();
                // История загружается отдельно от текущих доступных остатков.
                var monthStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                db.ShopOrders.Add(new ShopOrder { AppUser = student, CreatedAt = monthStart.AddMonths(-1).AddDays(5),
                    RequestId = Guid.NewGuid(), Lines = new() {
                        new OrderLine { StockItemId = item.Id, Quantity = 1, UnitPrice = price } } });
            }
            await db.SaveChangesAsync();
        }
    }
}
