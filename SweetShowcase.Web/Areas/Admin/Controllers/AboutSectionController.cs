using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SweetShowcase.Web.Data;
using SweetShowcase.Web.Models.Entities;

namespace SweetShowcase.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class AboutSectionController : Controller
    {
        private readonly AppDbContext _context;
        private readonly SweetShowcase.Web.Services.Interfaces.IFileStorageService _fileStorage;

        public AboutSectionController(AppDbContext context, SweetShowcase.Web.Services.Interfaces.IFileStorageService fileStorage)
        {
            _context = context;
            _fileStorage = fileStorage;
        }

        public async Task<IActionResult> Edit()
        {
            var about = await _context.AboutSections.FirstOrDefaultAsync(a => a.Id == 1);
            if (about == null)
            {
                about = new AboutSection();
                _context.AboutSections.Add(about);
                await _context.SaveChangesAsync();
            }
            return View(about);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Content,ImageUrl")] AboutSection aboutSection, IFormFile? aboutImage)
        {
            if (id != aboutSection.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (aboutImage != null)
                    {
                        if (!string.IsNullOrEmpty(aboutSection.ImageUrl))
                        {
                            _fileStorage.DeleteFile(aboutSection.ImageUrl);
                        }
                        aboutSection.ImageUrl = await _fileStorage.SaveFileAsync(aboutImage, "about");
                    }
                    _context.Update(aboutSection);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Hakkımızda alanı başarıyla güncellendi.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AboutSectionExists(aboutSection.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Edit));
            }
            return View(aboutSection);
        }

        private bool AboutSectionExists(int id)
        {
            return _context.AboutSections.Any(e => e.Id == id);
        }
    }
}
