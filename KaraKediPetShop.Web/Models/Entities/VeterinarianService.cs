namespace KaraKediPetShop.Web.Models.Entities
{
    public class VeterinarianService
    {
        public string VeterinarianId { get; set; } = string.Empty;
        public ApplicationUser? Veterinarian { get; set; }

        public int ServiceId { get; set; }
        public Service? Service { get; set; }
    }
}
