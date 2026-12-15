using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ShoePractice.Data;
using ShoePractice.Models;
using ShoePractice.Services;
namespace ShoePractice.Pages;
public class IndexModel : PageModel
{
    private readonly ShopDb db;
    private readonly Catalog catalog;
    public IndexModel(ShopDb db, Catalog catalog) { this.db = db; this.catalog = catalog; }
    [BindProperty(SupportsGet = true)] public string? Search { get; set; }
    [BindProperty(SupportsGet = true)] public int? CategoryId { get; set; }
    [BindProperty(SupportsGet = true)] public string? Sort { get; set; }
    public List<Category> Categories { get; set; } = new();
    public List<ProductCard> Cards { get; set; } = new();
    public async Task OnGetAsync()
    {
        Categories = await db.Categories.OrderBy(x => x.Name).ToListAsync();
        Cards = await catalog.ListAsync(Search, CategoryId, Sort);
    }
    public async Task<IActionResult> OnGetCardsAsync()
    {
        return Partial("_Cards", await catalog.ListAsync(Search, CategoryId, Sort));
    }
}
