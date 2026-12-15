using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShoePractice.Data;
using ShoePractice.Models;
namespace ShoePractice.Pages.Products;
public class EditModel : PageModel
{
    private readonly ShopDb db;
    public EditModel(ShopDb db) { this.db = db; }
    [BindProperty] public ProductInput Input { get; set; } = new();
    public SelectList Categories { get; set; } = default!;
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        await LoadCategoriesAsync();
        if (id == null) return Page();
        var product = await db.Products.FindAsync(id);
        if (product == null) return NotFound();
        Input = new ProductInput { Name = product.Name, Manufacturer = product.Manufacturer,
            Description = product.Description, Price = product.Price, CategoryId = product.CategoryId };
        return Page();
    }
    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (!await db.Categories.AnyAsync(x => x.Id == Input.CategoryId))
            ModelState.AddModelError("Input.CategoryId", "Категория не найдена.");
        if (!ModelState.IsValid) { await LoadCategoriesAsync(); return Page(); }
        var product = id == null ? new Product() : await db.Products.FindAsync(id);
        if (product == null) return NotFound();
        Input.ApplyTo(product);
        if (id == null) db.Products.Add(product);
        await db.SaveChangesAsync();
        TempData["Message"] = "Товар сохранён.";
        return RedirectToPage("/Index");
    }
    private async Task LoadCategoriesAsync()
    {
        Categories = new SelectList(await db.Categories.OrderBy(x => x.Name).ToListAsync(), "Id", "Name");
    }
}
