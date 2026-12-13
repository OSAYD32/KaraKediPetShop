using KaraKediPetShop.Web.Data;
using KaraKediPetShop.Web.Models.Entities;
using KaraKediPetShop.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KaraKediPetShop.Web.Controllers
{
    [Authorize]
    public class PetsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PetsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private string GetCurrentUserId() => _userManager.GetUserId(User)!;

        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            var pets = await _context.Pets
                .Where(p => p.OwnerId == userId)
                .Include(p => p.Vaccinations)
                .Include(p => p.Appointments)
                .ToListAsync();

            return View(pets);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var userId = GetCurrentUserId();
            var pet = await _context.Pets
                .Include(p => p.Vaccinations)
                .Include(p => p.Appointments)
                    .ThenInclude(a => a.Service)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pet == null) return NotFound();

            if (pet.OwnerId != userId && !User.IsInRole("Admin") && !User.IsInRole("Veteriner"))
            {
                return Forbid();
            }

            return View(pet);
        }

        public IActionResult Create() => View(new PetViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PetViewModel model)
        {
            if (model.BirthDate > DateTime.Today)
            {
                ModelState.AddModelError("BirthDate", "Doğum tarihi bugünden ileri bir tarih olamaz.");
            }

            if (ModelState.IsValid)
            {
                var pet = new Pet
                {
                    Name = model.Name,
                    Species = model.Species,
                    Breed = model.Breed,
                    BirthDate = model.BirthDate,
                    Weight = model.Weight,
                    PhotoUrl = model.PhotoUrl,
                    OwnerId = GetCurrentUserId()
                };

                _context.Pets.Add(pet);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"{pet.Name} başarıyla profilinize eklendi.";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var userId = GetCurrentUserId();
            var pet = await _context.Pets.FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == userId);
            if (pet == null) return NotFound();

            return View(new PetViewModel
            {
                Id = pet.Id,
                Name = pet.Name,
                Species = pet.Species,
                Breed = pet.Breed,
                BirthDate = pet.BirthDate,
                Weight = pet.Weight,
                PhotoUrl = pet.PhotoUrl
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PetViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (model.BirthDate > DateTime.Today)
            {
                ModelState.AddModelError("BirthDate", "Doğum tarihi bugünden ileri bir tarih olamaz.");
            }

            if (ModelState.IsValid)
            {
                var userId = GetCurrentUserId();
                var pet = await _context.Pets.FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == userId);
                if (pet == null) return NotFound();

                pet.Name = model.Name;
                pet.Species = model.Species;
                pet.Breed = model.Breed;
                pet.BirthDate = model.BirthDate;
                pet.Weight = model.Weight;
                pet.PhotoUrl = model.PhotoUrl;

                _context.Update(pet);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Evcil hayvan bilgileri güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetCurrentUserId();
            var pet = await _context.Pets.FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == userId);
            if (pet != null)
            {
                _context.Pets.Remove(pet);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Evcil hayvan kaydı silindi.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddVaccination(int petId, string vaccineName, DateTime administeredDate, DateTime? nextDueDate)
        {
            var userId = GetCurrentUserId();
            var pet = await _context.Pets.FirstOrDefaultAsync(p => p.Id == petId);
            if (pet == null) return NotFound();

            if (pet.OwnerId != userId && !User.IsInRole("Admin") && !User.IsInRole("Veteriner"))
            {
                return Forbid();
            }

            if (string.IsNullOrWhiteSpace(vaccineName))
            {
                TempData["Error"] = "Aşı adı boş bırakılamaz.";
                return RedirectToAction(nameof(Details), new { id = petId });
            }

            _context.Vaccinations.Add(new Vaccination
            {
                PetId = petId,
                VaccineName = vaccineName,
                AdministeredDate = administeredDate,
                NextDueDate = nextDueDate
            });

            await _context.SaveChangesAsync();
            TempData["Success"] = "Aşı kaydı sağlık karnesine eklendi.";
            return RedirectToAction(nameof(Details), new { id = petId });
        }
    }
}
