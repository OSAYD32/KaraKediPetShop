using KaraKediPetShop.Web.Data;
using KaraKediPetShop.Web.Models.Entities;
using KaraKediPetShop.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KaraKediPetShop.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class VeterinariansController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public VeterinariansController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var vetsInRole = await _userManager.GetUsersInRoleAsync("Veteriner");
            var vetIds = vetsInRole.Select(v => v.Id).ToList();

            var vets = await _context.Users
                .Where(u => vetIds.Contains(u.Id))
                .Include(u => u.Clinic)
                .Include(u => u.VeterinarianServices)
                    .ThenInclude(vs => vs.Service)
                .Include(u => u.Availabilities)
                .ToListAsync();

            return View(vets);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Clinics = new SelectList(await _context.Clinics.ToListAsync(), "Id", "Name");
            ViewBag.Services = await _context.Services.ToListAsync();
            return View(new VeterinarianViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VeterinarianViewModel model)
        {
            if (ModelState.IsValid)
            {
                var vet = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FullName = model.FullName,
                    Specialization = model.Specialization,
                    ClinicId = model.ClinicId,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(vet, model.Password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(vet, "Veteriner");

                    if (model.SelectedServiceIds != null && model.SelectedServiceIds.Any())
                    {
                        foreach (var serviceId in model.SelectedServiceIds)
                        {
                            _context.VeterinarianServices.Add(new VeterinarianService
                            {
                                VeterinarianId = vet.Id,
                                ServiceId = serviceId
                            });
                        }
                        await _context.SaveChangesAsync();
                    }

                    TempData["Success"] = "Veteriner hekim başarıyla kadroya eklendi.";
                    return RedirectToAction(nameof(Index));
                }

                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
            }

            ViewBag.Clinics = new SelectList(await _context.Clinics.ToListAsync(), "Id", "Name", model.ClinicId);
            ViewBag.Services = await _context.Services.ToListAsync();
            return View(model);
        }

        public async Task<IActionResult> ManageAvailability(string id)
        {
            var vet = await _context.Users
                .Include(u => u.Availabilities)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (vet == null) return NotFound();
            return View(vet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddAvailability(string veterinarianId, DayOfWeek dayOfWeek, TimeSpan startTime, TimeSpan endTime)
        {
            if (endTime <= startTime)
            {
                TempData["Error"] = "Bitiş saati başlangıç saatinden sonra olmalıdır.";
                return RedirectToAction(nameof(ManageAvailability), new { id = veterinarianId });
            }

            _context.VeterinarianAvailabilities.Add(new VeterinarianAvailability
            {
                VeterinarianId = veterinarianId,
                DayOfWeek = dayOfWeek,
                StartTime = startTime,
                EndTime = endTime
            });

            await _context.SaveChangesAsync();
            TempData["Success"] = "Çalışma saati eklendi.";
            return RedirectToAction(nameof(ManageAvailability), new { id = veterinarianId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAvailability(int id, string veterinarianId)
        {
            var item = await _context.VeterinarianAvailabilities.FindAsync(id);
            if (item != null)
            {
                _context.VeterinarianAvailabilities.Remove(item);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Çalışma saati silindi.";
            }
            return RedirectToAction(nameof(ManageAvailability), new { id = veterinarianId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var vet = await _userManager.FindByIdAsync(id);
            if (vet != null)
            {
                await _userManager.DeleteAsync(vet);
                TempData["Success"] = "Veteriner hekim kaydı silindi.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
