using KaraKediPetShop.Web.Data;
using KaraKediPetShop.Web.Models.Entities;
using KaraKediPetShop.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KaraKediPetShop.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ServicesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ServicesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var services = await _context.Services.Include(s => s.Clinic).ToListAsync();
            return View(services);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Clinics = new SelectList(await _context.Clinics.ToListAsync(), "Id", "Name");
            return View(new ServiceViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceViewModel model)
        {
            if (ModelState.IsValid)
            {
                var service = new Service
                {
                    Name = model.Name,
                    Description = model.Description,
                    DurationMinutes = model.DurationMinutes,
                    Price = model.Price,
                    ClinicId = model.ClinicId
                };

                _context.Services.Add(service);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Hizmet başarıyla eklendi.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Clinics = new SelectList(await _context.Clinics.ToListAsync(), "Id", "Name", model.ClinicId);
            return View(model);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var service = await _context.Services.FindAsync(id);
            if (service == null) return NotFound();

            var model = new ServiceViewModel
            {
                Id = service.Id,
                Name = service.Name,
                Description = service.Description,
                DurationMinutes = service.DurationMinutes,
                Price = service.Price,
                ClinicId = service.ClinicId
            };

            ViewBag.Clinics = new SelectList(await _context.Clinics.ToListAsync(), "Id", "Name", model.ClinicId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ServiceViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var service = await _context.Services.FindAsync(id);
                if (service == null) return NotFound();

                service.Name = model.Name;
                service.Description = model.Description;
                service.DurationMinutes = model.DurationMinutes;
                service.Price = model.Price;
                service.ClinicId = model.ClinicId;

                _context.Update(service);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Hizmet güncellendi.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Clinics = new SelectList(await _context.Clinics.ToListAsync(), "Id", "Name", model.ClinicId);
            return View(model);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var service = await _context.Services
                .Include(s => s.Clinic)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (service == null) return NotFound();

            return View(service);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service != null)
            {
                _context.Services.Remove(service);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Hizmet silindi.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
