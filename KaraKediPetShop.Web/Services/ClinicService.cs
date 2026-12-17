using KaraKediPetShop.Web.Data;
using KaraKediPetShop.Web.Models.DTOs;
using KaraKediPetShop.Web.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KaraKediPetShop.Web.Services
{
    public class ClinicService : IClinicService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ClinicService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<List<ClinicDto>> GetClinicsAsync()
        {
            return await _context.Clinics
                .OrderBy(c => c.Name)
                .Select(c => new ClinicDto(
                    c.Id,
                    c.Name,
                    c.Address,
                    c.Phone,
                    c.OpeningTime.ToString(@"hh\:mm"),
                    c.ClosingTime.ToString(@"hh\:mm")
                ))
                .ToListAsync();
        }

        public async Task<List<ServiceDto>> GetServicesAsync(int? clinicId = null)
        {
            var query = _context.Services.Include(s => s.Clinic).AsQueryable();

            if (clinicId.HasValue)
            {
                query = query.Where(s => s.ClinicId == clinicId.Value);
            }

            return await query
                .OrderBy(s => s.Price)
                .Select(s => new ServiceDto(
                    s.Id,
                    s.Name,
                    s.Description,
                    s.DurationMinutes,
                    s.Price,
                    s.ClinicId,
                    s.Clinic != null ? s.Clinic.Name : string.Empty
                ))
                .ToListAsync();
        }

        public async Task<List<VeterinarianDto>> GetVeterinariansAsync(int? serviceId = null)
        {
            var vetsInRole = await _userManager.GetUsersInRoleAsync("Veteriner");
            var vetIds = vetsInRole.Select(v => v.Id).ToList();

            var query = _context.Users
                .Where(u => vetIds.Contains(u.Id))
                .Include(u => u.Clinic)
                .Include(u => u.VeterinarianServices)
                    .ThenInclude(vs => vs.Service)
                .AsQueryable();

            if (serviceId.HasValue)
            {
                query = query.Where(u => u.VeterinarianServices.Any(vs => vs.ServiceId == serviceId.Value));
            }

            return await query
                .OrderBy(u => u.FullName)
                .Select(u => new VeterinarianDto(
                    u.Id,
                    u.FullName,
                    u.Email ?? string.Empty,
                    u.Specialization ?? string.Empty,
                    u.Clinic != null ? u.Clinic.Name : string.Empty,
                    u.VeterinarianServices
                        .Where(vs => vs.Service != null)
                        .Select(vs => vs.Service!.Name)
                        .ToList()
                ))
                .ToListAsync();
        }

        public async Task<List<AvailableSlotDto>> GetAvailableSlotsAsync(string veterinarianId, int serviceId, DateTime date)
        {
            var service = await _context.Services.FindAsync(serviceId);
            if (service == null) return new List<AvailableSlotDto>();

            var targetDay = date.DayOfWeek;
            var availabilities = await _context.VeterinarianAvailabilities
                .Where(a => a.VeterinarianId == veterinarianId && a.DayOfWeek == targetDay)
                .ToListAsync();

            if (!availabilities.Any()) return new List<AvailableSlotDto>();

            var dayStart = date.Date;
            var dayEnd = dayStart.AddDays(1);

            var bookedAppointments = await _context.Appointments
                .Where(a => a.VeterinarianId == veterinarianId &&
                            a.Status != AppointmentStatus.Reddedildi &&
                            a.AppointmentDateTime >= dayStart &&
                            a.AppointmentDateTime < dayEnd)
                .ToListAsync();

            var slots = new List<AvailableSlotDto>();
            var duration = TimeSpan.FromMinutes(service.DurationMinutes);

            foreach (var av in availabilities)
            {
                var current = av.StartTime;
                while (current + duration <= av.EndTime)
                {
                    var slotStart = dayStart.Add(current);
                    var slotEnd = slotStart.Add(duration);

                    var hasConflict = bookedAppointments.Any(b =>
                    {
                        var bStart = b.AppointmentDateTime;
                        var bEnd = bStart.AddMinutes(b.DurationMinutes);
                        return slotStart < bEnd && bStart < slotEnd;
                    });

                    if (!hasConflict && slotStart > DateTime.Now)
                    {
                        slots.Add(new AvailableSlotDto(
                            current.ToString(@"hh\:mm"),
                            (current + duration).ToString(@"hh\:mm"),
                            slotStart.ToString("yyyy-MM-ddTHH:mm")
                        ));
                    }

                    current = current.Add(TimeSpan.FromMinutes(30));
                }
            }

            return slots.OrderBy(s => s.StartTime).ToList();
        }

        public async Task<List<AppointmentSummaryDto>> GetAppointmentsAsync(AppointmentStatus? status = null)
        {
            var query = _context.Appointments
                .Include(a => a.Pet)
                    .ThenInclude(p => p!.Owner)
                .Include(a => a.Service)
                .Include(a => a.Veterinarian)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(a => a.Status == status.Value);
            }

            return await query
                .OrderByDescending(a => a.AppointmentDateTime)
                .Select(a => new AppointmentSummaryDto(
                    a.Id,
                    a.Pet != null ? a.Pet.Name : string.Empty,
                    a.Pet != null ? a.Pet.Species : string.Empty,
                    a.Pet != null && a.Pet.Owner != null ? a.Pet.Owner.FullName : string.Empty,
                    a.Veterinarian != null ? a.Veterinarian.FullName : string.Empty,
                    a.Service != null ? a.Service.Name : string.Empty,
                    a.AppointmentDateTime,
                    a.DurationMinutes,
                    a.Price,
                    a.Status.ToString()
                ))
                .ToListAsync();
        }
    }
}
