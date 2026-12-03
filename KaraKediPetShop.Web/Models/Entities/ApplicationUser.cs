using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace KaraKediPetShop.Web.Models.Entities
{
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        // للأطباء البيطريين فقط
        [StringLength(150)]
        public string? Specialization { get; set; }

        public int? ClinicId { get; set; }
        public Clinic? Clinic { get; set; }

        // العلاقات
        public ICollection<Pet> Pets { get; set; } = new List<Pet>();
        public ICollection<VeterinarianService> VeterinarianServices { get; set; } = new List<VeterinarianService>();
        public ICollection<VeterinarianAvailability> Availabilities { get; set; } = new List<VeterinarianAvailability>();
        public ICollection<Appointment> VeterinarianAppointments { get; set; } = new List<Appointment>();
    }
}
