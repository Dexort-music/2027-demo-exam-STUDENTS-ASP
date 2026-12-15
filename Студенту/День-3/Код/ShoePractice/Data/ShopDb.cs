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

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<ShopOrder> ShopOrders => Set<ShopOrder>();
    public DbSet<OrderLine> OrderLines => Set<OrderLine>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<AppUser>().HasIndex(x => x.Login).IsUnique();
        model.Entity<Role>().HasIndex(x => x.Name).IsUnique();
        model.Entity<ShopOrder>().HasIndex(x => x.RequestId).IsUnique();
        model.Entity<AppUser>().HasOne(x => x.Role).WithMany()
            .HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<ShopOrder>().HasOne(x => x.AppUser).WithMany()
            .HasForeignKey(x => x.AppUserId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<OrderLine>().HasOne(x => x.StockItem).WithMany()
            .HasForeignKey(x => x.StockItemId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Category>().HasIndex(x => x.Name).IsUnique();
        model.Entity<ShoeSize>().HasIndex(x => x.Label).IsUnique();
        model.Entity<StockItem>().HasIndex(x => new { x.ProductId, x.ShoeSizeId }).IsUnique();
        model.Entity<Product>().HasOne(x => x.Category).WithMany()
            .HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
    }
}
