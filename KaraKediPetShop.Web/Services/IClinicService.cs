using KaraKediPetShop.Web.Models.DTOs;
using KaraKediPetShop.Web.Models.Entities;

namespace KaraKediPetShop.Web.Services
{
    public interface IClinicService
    {
        Task<List<ClinicDto>> GetClinicsAsync();
        Task<List<ServiceDto>> GetServicesAsync(int? clinicId = null);
        Task<List<VeterinarianDto>> GetVeterinariansAsync(int? serviceId = null);
        Task<List<AvailableSlotDto>> GetAvailableSlotsAsync(string veterinarianId, int serviceId, DateTime date);
        Task<List<AppointmentSummaryDto>> GetAppointmentsAsync(AppointmentStatus? status = null);
    }
}
