using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SweetShowcase.Web.Data;
using SweetShowcase.Web.Models.Entities;

namespace SweetShowcase.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class SiteSettingsController : Controller
    {
        private readonly AppDbContext _context;

        public SiteSettingsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Admin/SiteSettings/Edit
        public async Task<IActionResult> Edit()
        {
            // Veritabanında her zaman tek bir ayar kaydı (Id=1) olacağını varsayıyoruz.
            var settings = await _context.SiteSettings.FirstOrDefaultAsync(s => s.Id == 1);
            
            if (settings == null)
            {
                // Eğer yanlışlıkla silinmişse yeni bir tane oluşturalım
                settings = new SiteSettings
                {
                    SiteName = "Pudra Pastası",
                    ContactEmail = "iletisim@pudrapastasi.com",
                    ContactPhone = "0555 555 55 55",
                    Address = "Adres",
                    FooterText = "Footer yazısı"
                };
                _context.SiteSettings.Add(settings);
                await _context.SaveChangesAsync();
            }

            return View(settings);
        }

        // POST: Admin/SiteSettings/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,SiteName,ContactEmail,ContactPhone,Address,FacebookUrl,InstagramUrl,FooterText")] SiteSettings siteSettings)
        {
            if (id != siteSettings.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(siteSettings);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Site ayarları başarıyla güncellendi.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SiteSettingsExists(siteSettings.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Edit)); // Aynı sayfada kal, başarı mesajı göster
            }
            return View(siteSettings);
        }

        private bool SiteSettingsExists(int id)
        {
            return _context.SiteSettings.Any(e => e.Id == id);
        }
    }
}
