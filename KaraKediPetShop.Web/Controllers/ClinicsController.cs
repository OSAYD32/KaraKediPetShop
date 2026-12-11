using KaraKediPetShop.Web.Data;
using KaraKediPetShop.Web.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KaraKediPetShop.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ClinicsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClinicsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Clinics.ToListAsync());
        }

        public IActionResult Create()
        {
            return View(new Clinic());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Clinic clinic)
        {
            if (clinic.ClosingTime <= clinic.OpeningTime)
            {
                ModelState.AddModelError("ClosingTime", "Kapanış saati açılış saatinden sonra olmalıdır.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(clinic);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Klinik başarıyla eklendi.";
                return RedirectToAction(nameof(Index));
            }
            return View(clinic);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var clinic = await _context.Clinics.FindAsync(id);
            if (clinic == null) return NotFound();
            return View(clinic);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Clinic clinic)
        {
            if (id != clinic.Id) return NotFound();

            if (clinic.ClosingTime <= clinic.OpeningTime)
            {
                ModelState.AddModelError("ClosingTime", "Kapanış saati açılış saatinden sonra olmalıdır.");
            }

            if (ModelState.IsValid)
            {
                _context.Update(clinic);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Klinik bilgileri güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            return View(clinic);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var clinic = await _context.Clinics.FirstOrDefaultAsync(m => m.Id == id);
            if (clinic == null) return NotFound();
            return View(clinic);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var clinic = await _context.Clinics.FindAsync(id);
            if (clinic != null)
            {
                _context.Clinics.Remove(clinic);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Klinik silindi.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
