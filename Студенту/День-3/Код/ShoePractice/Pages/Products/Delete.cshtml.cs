using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ShoePractice.Data;
using ShoePractice.Models;
namespace ShoePractice.Pages.Products;
public class DeleteModel : PageModel
{
    private readonly ShopDb db;
    public DeleteModel(ShopDb db) { this.db = db; }
    public Product Product { get; set; } = default!;
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var product = await db.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (product == null) return NotFound();
        Product = product;
        return Page();
    }
    public async Task<IActionResult> OnPostAsync(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product == null) return NotFound();
        Product = product;
        db.Products.Remove(product);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Товар используется в других данных. Удаление отменено.");
            return Page();
        }
        TempData["Message"] = "Товар удалён.";
        return RedirectToPage("/Index");
    }
}
