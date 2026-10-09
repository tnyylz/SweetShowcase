using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SweetShowcase.Web.Data;

namespace SweetShowcase.Web.Controllers;

public class SweetsController : Controller
{
    private readonly AppDbContext _context;

    public SweetsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(Guid? categoryId)
    {
        var query = _context.Sweets
            .Include(s => s.Category)
            .Where(s => s.IsActive);

        if (categoryId.HasValue)
        {
            query = query.Where(s => s.CategoryId == categoryId);
        }

        var sweets = await query.OrderBy(s => s.DisplayOrder).ToListAsync();
        var categories = await _context.Categories.OrderBy(c => c.DisplayOrder).ToListAsync();

        ViewBag.Categories = categories;
        ViewBag.CurrentCategoryId = categoryId;

        return View(sweets);
    }

    public async Task<IActionResult> Detail(string slug)
    {
        if (string.IsNullOrEmpty(slug)) return NotFound();

        var sweet = await _context.Sweets
            .Include(s => s.Category)
            .Include(s => s.Images.OrderBy(i => i.DisplayOrder))
            .FirstOrDefaultAsync(s => s.Slug == slug && s.IsActive);

        if (sweet == null) return NotFound();

        var cookieName = $"_sweet_view_{sweet.Id}";
        if (!Request.Cookies.ContainsKey(cookieName))
        {
            sweet.ViewCount++;
            await _context.SaveChangesAsync();
            Response.Cookies.Append(cookieName, "true", new CookieOptions
            {
                Expires = DateTime.UtcNow.AddHours(24),
                HttpOnly = true,
                IsEssential = true
            });
        }

        var relatedSweetsQuery = await _context.Sweets
            .Where(s => s.IsActive && s.Id != sweet.Id && s.CategoryId == sweet.CategoryId)
            .ToListAsync();

        var relatedSweets = relatedSweetsQuery
            .OrderBy(s => Guid.NewGuid())
            .Take(3)
            .ToList();

        ViewBag.RelatedSweets = relatedSweets;

        return View(sweet);
    }
}
