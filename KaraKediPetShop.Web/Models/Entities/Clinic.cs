using System.ComponentModel.DataAnnotations;

namespace KaraKediPetShop.Web.Models.Entities
{
    public class Clinic
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Klinik adı zorunludur.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adres alanı zorunludur.")]
        [StringLength(250)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public TimeSpan OpeningTime { get; set; } = new TimeSpan(9, 0, 0);

        [Required]
        public TimeSpan ClosingTime { get; set; } = new TimeSpan(18, 0, 0);

        public ICollection<Service> Services { get; set; } = new List<Service>();
        public ICollection<ApplicationUser> Veterinarians { get; set; } = new List<ApplicationUser>();
    }
}
