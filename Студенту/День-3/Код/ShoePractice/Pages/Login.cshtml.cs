using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ShoePractice.Data;
namespace ShoePractice.Pages;
public class LoginModel : PageModel
{
    private readonly ShopDb db;
    public LoginModel(ShopDb db) { this.db = db; }
    [BindProperty] public string Login { get; set; } = "";
    public void OnGet() { }
    public async Task<IActionResult> OnPostAsync(string? returnUrl)
    {
        var user = await db.AppUsers.Include(x => x.Role).FirstOrDefaultAsync(x => x.Login == (Login ?? "").Trim());
        if (user == null) { ModelState.AddModelError("", "Логин не найден."); return Page(); }
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FullName), new Claim(ClaimTypes.Role, user.Role!.Name) };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl! : Url.Page("/Index")!);
    }
}
