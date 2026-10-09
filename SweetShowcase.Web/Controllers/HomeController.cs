using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SweetShowcase.Web.Data;
using SweetShowcase.Web.Models;
using SweetShowcase.Web.Models.ViewModels;

namespace SweetShowcase.Web.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomeIndexViewModel
        {
            HeroSection = await _context.HeroSections.FirstOrDefaultAsync(),
            AboutSection = await _context.AboutSections.FirstOrDefaultAsync(),
            FeaturedSweets = await _context.Sweets
                .Include(s => s.Category)
                .Where(s => s.IsActive)
                .OrderBy(s => s.DisplayOrder)
                .ToListAsync()
        };

        return View(model);
    }

    public async Task<IActionResult> About()
    {
        var aboutSection = await _context.AboutSections.FirstOrDefaultAsync();
        return View(aboutSection);
    }

    public IActionResult Contact()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(int? statusCode = null)
    {
        ViewBag.StatusCode = statusCode;
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
