using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using ShoePractice.Data;
using ShoePractice.Services;

// Числовые поля формы используют точку как разделитель дробной части.
System.Globalization.CultureInfo.DefaultThreadCurrentCulture = System.Globalization.CultureInfo.GetCultureInfo("en-US");
System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo("ru-RU");
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages(options => {
    options.Conventions.AuthorizeFolder("/Products", "Staff");
    options.Conventions.AllowAnonymousToPage("/Products/Details");
    options.Conventions.AuthorizePage("/Order");
    options.Conventions.AuthorizePage("/Orders", "Staff");
});
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options => {
    options.LoginPath = "/Login";
    options.AccessDeniedPath = "/Denied";
});
builder.Services.AddAuthorization(options =>
    options.AddPolicy("Staff", policy => policy.RequireRole("Менеджер", "Администратор")));
builder.Services.AddDbContext<ShopDb>(options =>
    options.UseSqlite("Data Source=" + Path.Combine(builder.Environment.ContentRootPath, "app.db")));
builder.Services.AddScoped<Catalog>();
var app = builder.Build();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
using (var scope = app.Services.CreateScope())
{
    await Seed.ApplyAsync(scope.ServiceProvider.GetRequiredService<ShopDb>());
}
app.Run();
