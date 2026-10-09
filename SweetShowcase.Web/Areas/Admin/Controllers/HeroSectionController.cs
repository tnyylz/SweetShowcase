using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SweetShowcase.Web.Data;
using SweetShowcase.Web.Models.Entities;

namespace SweetShowcase.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class HeroSectionController : Controller
    {
        private readonly AppDbContext _context;
        private readonly SweetShowcase.Web.Services.Interfaces.IFileStorageService _fileStorage;

        public HeroSectionController(AppDbContext context, SweetShowcase.Web.Services.Interfaces.IFileStorageService fileStorage)
        {
            _context = context;
            _fileStorage = fileStorage;
        }

        public async Task<IActionResult> Edit()
        {
            var hero = await _context.HeroSections.FirstOrDefaultAsync(h => h.Id == 1);
            if (hero == null)
            {
                hero = new HeroSection();
                _context.HeroSections.Add(hero);
                await _context.SaveChangesAsync();
            }
            return View(hero);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Subtitle,BackgroundImageUrl,MobileBackgroundImageUrl,CtaText,CtaLink")] HeroSection heroSection, IFormFile? backgroundImage, IFormFile? mobileBackgroundImage)
        {
            if (id != heroSection.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (backgroundImage != null)
                    {
                        if (!string.IsNullOrEmpty(heroSection.BackgroundImageUrl))
                        {
                            _fileStorage.DeleteFile(heroSection.BackgroundImageUrl);
                        }
                        heroSection.BackgroundImageUrl = await _fileStorage.SaveFileAsync(backgroundImage, "hero");
                    }
                    
                    if (mobileBackgroundImage != null)
                    {
                        if (!string.IsNullOrEmpty(heroSection.MobileBackgroundImageUrl))
                        {
                            _fileStorage.DeleteFile(heroSection.MobileBackgroundImageUrl);
                        }
                        heroSection.MobileBackgroundImageUrl = await _fileStorage.SaveFileAsync(mobileBackgroundImage, "hero");
                    }
                    _context.Update(heroSection);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Ana sayfa karşılama alanı başarıyla güncellendi.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HeroSectionExists(heroSection.Id)) return NotFound();
                    else throw;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Görsel yüklenirken hata oluştu (Sunucu Hatası): " + ex.Message + " | Inner: " + ex.InnerException?.Message);
                }
                
                if (ModelState.ErrorCount == 0) return RedirectToAction(nameof(Edit));
            }
            return View(heroSection);
        }

        private bool HeroSectionExists(int id)
        {
            return _context.HeroSections.Any(e => e.Id == id);
        }
    }
}
