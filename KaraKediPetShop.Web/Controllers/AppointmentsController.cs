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
    [Authorize]
    public class AppointmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AppointmentsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private string GetCurrentUserId() => _userManager.GetUserId(User)!;

        // قائمة مواعيد العضو (أو جميع المواعيد للأدمن)
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            var query = _context.Appointments
                .Include(a => a.Pet)
                .Include(a => a.Service)
                    .ThenInclude(s => s!.Clinic)
                .Include(a => a.Veterinarian)
                .AsQueryable();

            if (!User.IsInRole("Admin"))
            {
                query = query.Where(a => a.Pet!.OwnerId == userId);
            }

            var appointments = await query
                .OrderByDescending(a => a.AppointmentDateTime)
                .ToListAsync();

            return View(appointments);
        }

        // صفحة حجز موعد جديد
        public async Task<IActionResult> Create()
        {
            await PopulateDropdownsAsync();
            return View(new AppointmentCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AppointmentCreateViewModel model)
        {
            var userId = GetCurrentUserId();

            // 1. التحقق من ملكية الحيوان الأليف
            var pet = await _context.Pets.FirstOrDefaultAsync(p => p.Id == model.PetId && p.OwnerId == userId);
            if (pet == null)
            {
                ModelState.AddModelError("PetId", "Geçersiz evcil hayvan seçimi.");
            }

            // 2. التحقق من الخدمة والطبيب
            var service = await _context.Services.Include(s => s.Clinic).FirstOrDefaultAsync(s => s.Id == model.ServiceId);
            var vet = await _context.Users
                .Include(u => u.VeterinarianServices)
                .Include(u => u.Availabilities)
                .FirstOrDefaultAsync(u => u.Id == model.VeterinarianId);

            if (service == null) ModelState.AddModelError("ServiceId", "Seçilen hizmet bulunamadı.");
            if (vet == null) ModelState.AddModelError("VeterinarianId", "Seçilen veteriner bulunamadı.");

            if (model.AppointmentDateTime <= DateTime.Now)
            {
                ModelState.AddModelError("AppointmentDateTime", "Randevu zamanı geçmiş bir tarih olamaz.");
            }

            if (ModelState.IsValid && service != null && vet != null && pet != null)
            {
                // 3. التحقق أن الطبيب يقدم هذه الخدمة
                var offersService = vet.VeterinarianServices.Any(vs => vs.ServiceId == service.Id);
                if (!offersService)
                {
                    ModelState.AddModelError("VeterinarianId", $"{vet.FullName} bu hizmeti vermemektedir.");
                }

                // 4. التحقق من جدول دوام الطبيب (Müsaitlik)
                var reqDay = model.AppointmentDateTime.DayOfWeek;
                var reqStart = model.AppointmentDateTime.TimeOfDay;
                var reqEnd = reqStart.Add(TimeSpan.FromMinutes(service.DurationMinutes));

                var isWorking = vet.Availabilities.Any(av =>
                    av.DayOfWeek == reqDay &&
                    reqStart >= av.StartTime &&
                    reqEnd <= av.EndTime);

                if (!isWorking)
                {
                    ModelState.AddModelError("AppointmentDateTime",
                        $"{vet.FullName}, seçilen gün ve saat aralığında çalışmamaktadır. Lütfen hekimin çalışma saatlerine uygun bir zaman seçiniz.");
                }

                // 5. التحقق من عدم وجود تعارض مع مواعيد أخرى لنفس الطبيب
                var newStart = model.AppointmentDateTime;
                var newEnd = newStart.AddMinutes(service.DurationMinutes);

                var existingAppointments = await _context.Appointments
                    .Where(a => a.VeterinarianId == vet.Id && a.Status != AppointmentStatus.Reddedildi)
                    .ToListAsync();

                var hasConflict = existingAppointments.Any(a =>
                {
                    var existingStart = a.AppointmentDateTime;
                    var existingEnd = existingStart.AddMinutes(a.DurationMinutes);
                    return newStart < existingEnd && existingStart < newEnd;
                });

                if (hasConflict)
                {
                    ModelState.AddModelError("AppointmentDateTime",
                        "Seçilen saatte veteriner hekimin başka bir randevusu bulunmaktadır (Çakışma tespit edildi). Lütfen farklı bir saat seçiniz.");
                }
            }

            if (ModelState.IsValid && service != null)
            {
                var appointment = new Appointment
                {
                    PetId = model.PetId,
                    ServiceId = model.ServiceId,
                    VeterinarianId = model.VeterinarianId,
                    AppointmentDateTime = model.AppointmentDateTime,
                    DurationMinutes = service.DurationMinutes,
                    Price = service.Price,
                    Status = AppointmentStatus.Bekliyor
                };

                _context.Appointments.Add(appointment);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Randevu talebiniz oluşturuldu. Veteriner hekim onayı bekleniyor.";
                return RedirectToAction(nameof(Index));
            }

            await PopulateDropdownsAsync(model.PetId, model.ServiceId, model.VeterinarianId);
            return View(model);
        }

        // إلغاء الموعد من قبل العضو إذا كان لا يزال قيد الانتظار
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = GetCurrentUserId();
            var appointment = await _context.Appointments
                .Include(a => a.Pet)
                .FirstOrDefaultAsync(a => a.Id == id && a.Pet!.OwnerId == userId);

            if (appointment == null) return NotFound();

            if (appointment.Status == AppointmentStatus.Bekliyor)
            {
                _context.Appointments.Remove(appointment);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Randevu talebiniz iptal edildi.";
            }
            else
            {
                TempData["Error"] = "Onaylanmış veya tamamlanmış randevular iptal edilemez.";
            }

            return RedirectToAction(nameof(Index));
        }

        // لوحة الطبيب البيطري (Veteriner Paneli)
        [Authorize(Roles = "Veteriner,Admin")]
        public async Task<IActionResult> VetDashboard()
        {
            var userId = GetCurrentUserId();
            var query = _context.Appointments
                .Include(a => a.Pet)
                    .ThenInclude(p => p!.Owner)
                .Include(a => a.Service)
                .Include(a => a.Veterinarian)
                .AsQueryable();

            if (!User.IsInRole("Admin"))
            {
                query = query.Where(a => a.VeterinarianId == userId);
            }

            var appointments = await query
                .OrderBy(a => a.Status)
                .ThenBy(a => a.AppointmentDateTime)
                .ToListAsync();

            return View(appointments);
        }

        // تحديث حالة الموعد وإضافة ملاحظات الفحص من قبل الطبيب
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Veteriner,Admin")]
        public async Task<IActionResult> UpdateStatus(int id, AppointmentStatus status, string? examinationNotes)
        {
            var userId = GetCurrentUserId();
            var appointment = await _context.Appointments.FirstOrDefaultAsync(a => a.Id == id);
            if (appointment == null) return NotFound();

            if (!User.IsInRole("Admin") && appointment.VeterinarianId != userId)
            {
                return Forbid();
            }

            appointment.Status = status;
            if (!string.IsNullOrWhiteSpace(examinationNotes))
            {
                appointment.ExaminationNotes = examinationNotes;
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Randevu durumu ve muayene notları güncellendi.";
            return RedirectToAction(nameof(VetDashboard));
        }

        private async Task PopulateDropdownsAsync(int? selectedPetId = null, int? selectedServiceId = null, string? selectedVetId = null)
        {
            var userId = GetCurrentUserId();
            var pets = await _context.Pets.Where(p => p.OwnerId == userId).ToListAsync();
            var services = await _context.Services.Include(s => s.Clinic).ToListAsync();
            var vetsInRole = await _userManager.GetUsersInRoleAsync("Veteriner");
            var vetIds = vetsInRole.Select(v => v.Id).ToList();
            var vets = await _context.Users
                .Where(u => vetIds.Contains(u.Id))
                .Include(u => u.VeterinarianServices)
                    .ThenInclude(vs => vs.Service)
                .Include(u => u.Availabilities)
                .ToListAsync();

            ViewBag.Pets = new SelectList(pets, "Id", "Name", selectedPetId);
            ViewBag.Services = new SelectList(services.Select(s => new
            {
                s.Id,
                DisplayText = $"{s.Name} ({s.DurationMinutes} dk - {s.Price:N2} ₺) - {s.Clinic?.Name}"
            }), "Id", "DisplayText", selectedServiceId);

            ViewBag.Veterinarians = new SelectList(vets.Select(v => new
            {
                v.Id,
                DisplayText = $"{v.FullName} ({v.Specialization})"
            }), "Id", "DisplayText", selectedVetId);

            ViewBag.VetDetails = vets;
        }
    }
}
