using System.ComponentModel.DataAnnotations;

namespace KaraKediPetShop.Web.Models.Entities
{
    public class VeterinarianAvailability
    {
        public int Id { get; set; }

        [Required]
        public string VeterinarianId { get; set; } = string.Empty;
        public ApplicationUser? Veterinarian { get; set; }

        [Required]
        public DayOfWeek DayOfWeek { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }
    }
}
