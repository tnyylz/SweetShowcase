using Microsoft.EntityFrameworkCore;
using SweetShowcase.Web.Data;
using SweetShowcase.Web.Models.Entities;

namespace SweetShowcase.Web.Middlewares
{
    public class SiteVisitMiddleware
    {
        private readonly RequestDelegate _next;

        public SiteVisitMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, AppDbContext dbContext)
        {
            // Yalnızca GET isteklerini, admin paneli olmayan ve statik dosya olmayan istekleri say
            if (context.Request.Method == "GET" && 
                context.Request.Path.HasValue &&
                !context.Request.Path.Value.StartsWith("/admin", StringComparison.OrdinalIgnoreCase) &&
                !context.Request.Path.Value.Contains("."))
            {
                var todayStr = DateTime.Now.ToString("yyyyMMdd");
                var cookieName = $"_site_visit_{todayStr}";
                
                // Kullanıcıda bugün için cookie yoksa sayacı artır
                if (!context.Request.Cookies.ContainsKey(cookieName))
                {
                    // Çerezi oluştur (24 saat geçerli)
                    context.Response.Cookies.Append(cookieName, "true", new CookieOptions
                    {
                        Expires = DateTime.UtcNow.AddHours(24),
                        HttpOnly = true,
                        IsEssential = true
                    });

                    // Veritabanını güncelle
                    var today = DateOnly.FromDateTime(DateTime.Now); 
                    var dailyVisit = await dbContext.DailyVisits.FirstOrDefaultAsync(v => v.Date == today);
                    
                    if (dailyVisit == null)
                    {
                        dailyVisit = new DailyVisit { Date = today, VisitCount = 1 };
                        dbContext.DailyVisits.Add(dailyVisit);
                    }
                    else
                    {
                        dailyVisit.VisitCount++;
                    }

                    await dbContext.SaveChangesAsync();
                }
            }

            // İsteği sonraki middleware'e aktar
            await _next(context);
        }
    }

    public static class SiteVisitMiddlewareExtensions
    {
        public static IApplicationBuilder UseSiteVisitTracking(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SiteVisitMiddleware>();
        }
    }
}
