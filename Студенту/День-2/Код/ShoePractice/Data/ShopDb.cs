using Microsoft.EntityFrameworkCore;
using ShoePractice.Models;

namespace ShoePractice.Data;

public class ShopDb : DbContext
{
    public ShopDb(DbContextOptions<ShopDb> options) : base(options) { }
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ShoeSize> ShoeSizes => Set<ShoeSize>();
    public DbSet<StockItem> StockItems => Set<StockItem>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Category>().HasIndex(x => x.Name).IsUnique();
        model.Entity<ShoeSize>().HasIndex(x => x.Label).IsUnique();
        model.Entity<StockItem>().HasIndex(x => new { x.ProductId, x.ShoeSizeId }).IsUnique();
        model.Entity<Product>().HasOne(x => x.Category).WithMany()
            .HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
    }
}
