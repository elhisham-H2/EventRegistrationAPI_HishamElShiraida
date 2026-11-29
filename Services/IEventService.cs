using EventRegistrationAPI_HishamElShiraida.DTOs;

namespace EventRegistrationAPI_HishamElShiraida.Services
{
    public interface IEventService
    {
        Task<IEnumerable<EventDto>> GetAllEventsAsync();
        Task<EventDto?> GetEventByIdAsync(int id);
        Task<IEnumerable<RegistrationDto>> GetRegistrationsForEventAsync(int eventId);
        Task<EventDto> CreateEventAsync(CreateEventDto createEventDto);
        Task<(bool Success, string? ErrorMessage, int? StatusCode, RegistrationDto? Registration)> RegisterStudentAsync(int eventId, CreateRegistrationDto createRegistrationDto);
    }
}
