using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KaraKediPetShop.Web.Models.Entities
{
    public enum AppointmentStatus
    {
        Bekliyor = 0,
        Onaylandi = 1,
        Reddedildi = 2,
        Tamamlandi = 3
    }

    public class Appointment
    {
        public int Id { get; set; }

        [Required]
        public DateTime AppointmentDateTime { get; set; }

        // مدة وسعر الخدمة وقت الحجز (للحفاظ على السجل التاريخي)
        public int DurationMinutes { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public AppointmentStatus Status { get; set; } = AppointmentStatus.Bekliyor;

        [StringLength(1000)]
        public string? ExaminationNotes { get; set; }

        public int PetId { get; set; }
        public Pet? Pet { get; set; }

        public int ServiceId { get; set; }
        public Service? Service { get; set; }

        [Required]
        public string VeterinarianId { get; set; } = string.Empty;
        public ApplicationUser? Veterinarian { get; set; }
    }
}
