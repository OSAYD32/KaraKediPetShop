namespace KaraKediPetShop.Web.Models.DTOs
{
    public record ClinicDto(int Id, string Name, string Address, string Phone, string OpeningTime, string ClosingTime);

    public record ServiceDto(int Id, string Name, string? Description, int DurationMinutes, decimal Price, int ClinicId, string ClinicName);

    public record VeterinarianDto(string Id, string FullName, string Email, string Specialization, string ClinicName, List<string> Services);

    public record AvailableSlotDto(string StartTime, string EndTime, string DateTimeIso);

    public record AppointmentSummaryDto(int Id, string PetName, string Species, string OwnerName, string VeterinarianName, string ServiceName, DateTime AppointmentDateTime, int DurationMinutes, decimal Price, string Status);
}
