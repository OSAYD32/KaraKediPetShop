using System.ComponentModel.DataAnnotations;

namespace KaraKediPetShop.Web.Models.ViewModels
{
    public class PetViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Evcil hayvan adı zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Adı")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tür seçimi zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Tür (Kedi, Köpek vb.)")]
        public string Species { get; set; } = "Kedi";

        [Required(ErrorMessage = "Irk bilgisi zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Irk")]
        public string Breed { get; set; } = string.Empty;

        [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Doğum Tarihi")]
        public DateTime BirthDate { get; set; } = DateTime.Today.AddYears(-1);

        [Required(ErrorMessage = "Kilo bilgisi zorunludur.")]
        [Range(0.1, 200.0, ErrorMessage = "Kilo 0.1 ile 200 kg arasında olmalıdır.")]
        [Display(Name = "Ağırlık (kg)")]
        public double Weight { get; set; } = 4.0;

        [Display(Name = "Fotoğraf URL (Opsiyonel)")]
        public string? PhotoUrl { get; set; }
    }
}
