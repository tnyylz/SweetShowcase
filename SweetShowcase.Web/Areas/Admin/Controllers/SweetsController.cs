using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SweetShowcase.Web.Data;
using SweetShowcase.Web.Models.Entities;
using SweetShowcase.Web.Services.Interfaces;

namespace SweetShowcase.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class SweetsController : Controller
{
    private readonly AppDbContext _context;
    private readonly IFileStorageService _fileStorage;

    public SweetsController(AppDbContext context, IFileStorageService fileStorage)
    {
        _context = context;
        _fileStorage = fileStorage;
    }

    public async Task<IActionResult> Index()
    {
        var sweets = await _context.Sweets
            .Include(s => s.Category)
            .OrderBy(s => s.DisplayOrder)
            .ToListAsync();
        return View(sweets);
    }

    [HttpGet]
    public async Task<IActionResult> Form(Guid? id)
    {
        ViewBag.Categories = new SelectList(await _context.Categories.OrderBy(c => c.DisplayOrder).ToListAsync(), "Id", "Name");
        
        if (id.HasValue)
        {
            var sweet = await _context.Sweets.FindAsync(id.Value);
            if (sweet == null) return NotFound();
            return View(sweet);
        }
        
        return View(new Sweet());
    }

    [HttpPost]
    public async Task<IActionResult> Form(Sweet model, IFormFile? coverImage)
    {
        if (ModelState.IsValid)
        {
            try 
            {
                if (coverImage != null)
                {
                    if (!string.IsNullOrEmpty(model.CoverImageUrl))
                    {
                        _fileStorage.DeleteFile(model.CoverImageUrl);
                    }
                    model.CoverImageUrl = await _fileStorage.SaveFileAsync(coverImage, "sweets");
                }

                if (string.IsNullOrEmpty(model.Slug) && !string.IsNullOrEmpty(model.Name))
                {
                    model.Slug = SweetShowcase.Web.Extensions.StringExtensions.ToSlug(model.Name);
                }
                
                if (model.Id == Guid.Empty)
                {
                    model.Id = Guid.NewGuid();
                    _context.Sweets.Add(model);
                }
                else
                {
                    _context.Sweets.Update(model);
                }
                
                model.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Resim yüklenirken hata oluştu (Sunucu Hatası): " + ex.Message + " | Inner: " + ex.InnerException?.Message);
            }
        }
        
        ViewBag.Categories = new SelectList(await _context.Categories.OrderBy(c => c.DisplayOrder).ToListAsync(), "Id", "Name", model.CategoryId);
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(Guid id)
    {
        var sweet = await _context.Sweets.FindAsync(id);
        if (sweet != null)
        {
            if (!string.IsNullOrEmpty(sweet.CoverImageUrl))
            {
                _fileStorage.DeleteFile(sweet.CoverImageUrl);
            }
            _context.Sweets.Remove(sweet);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
