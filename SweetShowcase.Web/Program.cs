using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using SweetShowcase.Web.Data;
using SweetShowcase.Web.Services.Interfaces;
using SweetShowcase.Web.Services.Implementations;
using SweetShowcase.Web.Middlewares;

using System.Text.Encodings.Web;
using System.Text.Unicode;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    // Global CSRF Protection
    options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute());
});
builder.Services.AddSingleton<HtmlEncoder>(HtmlEncoder.Create(allowedRanges: new[] { UnicodeRanges.All }));
builder.Services.AddScoped<IFileStorageService, LocalFileStorageService>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Admin/Auth/Login";
        options.LogoutPath = "/Admin/Auth/Logout";
        options.AccessDeniedPath = "/Admin/Auth/AccessDenied";
        options.Cookie.Name = "SweetShowcase.AdminAuth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // HTTPS only
        options.Cookie.SameSite = SameSiteMode.Strict;
    });

var app = builder.Build();

// Backfill missing slugs
try 
{
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var sweetsWithoutSlug = context.Sweets.Where(s => string.IsNullOrEmpty(s.Slug)).ToList();
        if (sweetsWithoutSlug.Any())
        {
            foreach (var sweet in sweetsWithoutSlug)
            {
                if (!string.IsNullOrEmpty(sweet.Name))
                {
                    sweet.Slug = SweetShowcase.Web.Extensions.StringExtensions.ToSlug(sweet.Name);
                }
            }
            context.SaveChanges();
        }
    }
}
catch (Exception ex)
{
    // Veritabanına henüz ulaşılamıyorsa veya sütunlar eksikse sitenin çökmesini engelle
    Console.WriteLine($"Startup DB Warning: {ex.Message}");
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}");

app.UseHttpsRedirection();
app.UseRouting();

app.UseSiteVisitTracking();

app.UseAuthentication();
app.UseAuthorization();

app.UseStaticFiles(); // Required for runtime uploaded files (like images)
app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "iletisim",
    pattern: "iletisim",
    defaults: new { controller = "Home", action = "Contact" });

app.MapControllerRoute(
    name: "hakkimizda",
    pattern: "hakkimizda",
    defaults: new { controller = "Home", action = "About" });

app.MapControllerRoute(
    name: "tatlilar",
    pattern: "tatlilar",
    defaults: new { controller = "Sweets", action = "Index" });

app.MapControllerRoute(
    name: "tatliDetay",
    pattern: "tatli/{slug}",
    defaults: new { controller = "Sweets", action = "Detail" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
