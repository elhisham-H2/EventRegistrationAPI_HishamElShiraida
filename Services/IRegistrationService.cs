using EventRegistrationAPI_HishamElShiraida.DTOs;

namespace EventRegistrationAPI_HishamElShiraida.Services
{
    public interface IRegistrationService
    {
        Task<(bool Success, string? ErrorMessage, int? StatusCode, RegistrationDto? Registration)> RegisterForEventAsync(int eventId, CreateRegistrationDto createRegistrationDto);
        Task<bool> DeleteRegistrationAsync(int registrationId);
    }
}
