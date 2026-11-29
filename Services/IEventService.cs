using EventRegistrationAPI_HishamElShiraida.DTOs;

namespace EventRegistrationAPI_HishamElShiraida.Services
{
    public interface IEventService
    {
        Task<IEnumerable<EventDto>> GetAllEventsAsync();
        Task<EventDto?> GetEventByIdAsync(int id);
        Task<IEnumerable<RegistrationDto>> GetRegistrationsForEventAsync(int eventId);
        Task<EventDto> CreateEventAsync(CreateEventDto createEventDto);
        Task<(bool Success, string? ErrorMessage, int? StatusCode, EventDto? Event)> UpdateEventAsync(int id, UpdateEventDto updateEventDto);
        Task<bool> DeleteEventAsync(int id);
        Task<(bool Success, string? ErrorMessage, int? StatusCode, RegistrationDto? Registration)> RegisterStudentAsync(int eventId, CreateRegistrationDto createRegistrationDto);
        Task<(bool Success, string? ErrorMessage, int? StatusCode)> CancelRegistrationAsync(int eventId, int registrationId);
    }
}
