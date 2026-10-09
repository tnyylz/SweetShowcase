using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SweetShowcase.Web.Data;

namespace SweetShowcase.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class DashboardController : Controller
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.SweetCount = await _context.Sweets.CountAsync();
        ViewBag.ActiveSweetCount = await _context.Sweets.CountAsync(s => s.IsActive);
        
        // 30 day visitor chart data
        var thirtyDaysAgo = DateOnly.FromDateTime(DateTime.Now.AddDays(-30));
        var visits = await _context.DailyVisits
            .Where(v => v.Date >= thirtyDaysAgo)
            .OrderBy(v => v.Date)
            .ToListAsync();
        
        var labels = visits.Select(v => v.Date.ToString("dd MMM")).ToList();
        var data = visits.Select(v => v.VisitCount).ToList();

        if (!labels.Any()) {
            labels.Add(DateTime.Now.ToString("dd MMM"));
            data.Add(0);
        }

        ViewBag.ChartLabels = System.Text.Json.JsonSerializer.Serialize(labels);
        ViewBag.ChartData = System.Text.Json.JsonSerializer.Serialize(data);

        // Top 5 sweets
        var topSweets = await _context.Sweets
            .Where(s => s.IsActive)
            .OrderByDescending(s => s.ViewCount)
            .Take(5)
            .ToListAsync();
        ViewBag.TopSweets = topSweets;
        
        // Today visitor count
        var today = DateOnly.FromDateTime(DateTime.Now);
        ViewBag.TodayVisits = visits.FirstOrDefault(v => v.Date == today)?.VisitCount ?? 0;

        return View();
    }
}
