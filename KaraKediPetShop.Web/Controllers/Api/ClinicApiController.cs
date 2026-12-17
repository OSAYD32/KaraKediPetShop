using KaraKediPetShop.Web.Models.Entities;
using KaraKediPetShop.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace KaraKediPetShop.Web.Controllers.Api
{
    [ApiController]
    [Route("api/clinic")]
    public class ClinicApiController : ControllerBase
    {
        private readonly IClinicService _clinicService;

        public ClinicApiController(IClinicService clinicService)
        {
            _clinicService = clinicService;
        }

        [HttpGet("clinics")]
        public async Task<IActionResult> GetClinics()
        {
            return Ok(await _clinicService.GetClinicsAsync());
        }

        [HttpGet("services")]
        public async Task<IActionResult> GetServices([FromQuery] int? clinicId)
        {
            return Ok(await _clinicService.GetServicesAsync(clinicId));
        }

        [HttpGet("veterinarians")]
        public async Task<IActionResult> GetVeterinarians([FromQuery] int? serviceId)
        {
            return Ok(await _clinicService.GetVeterinariansAsync(serviceId));
        }

        [HttpGet("available-slots")]
        public async Task<IActionResult> GetAvailableSlots([FromQuery] string veterinarianId, [FromQuery] int serviceId, [FromQuery] DateTime date)
        {
            if (string.IsNullOrWhiteSpace(veterinarianId))
                return BadRequest("veterinarianId zorunludur.");

            return Ok(await _clinicService.GetAvailableSlotsAsync(veterinarianId, serviceId, date));
        }

        [HttpGet("appointments")]
        public async Task<IActionResult> GetAppointments([FromQuery] AppointmentStatus? status)
        {
            return Ok(await _clinicService.GetAppointmentsAsync(status));
        }
    }
}
