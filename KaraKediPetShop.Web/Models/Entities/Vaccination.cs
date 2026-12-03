using System.ComponentModel.DataAnnotations;

namespace KaraKediPetShop.Web.Models.Entities
{
    public class Vaccination
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Aşı adı zorunludur.")]
        [StringLength(100)]
        public string VaccineName { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime AdministeredDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? NextDueDate { get; set; }

        public int PetId { get; set; }
        public Pet? Pet { get; set; }
    }
}
