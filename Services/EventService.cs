using EventRegistrationAPI_HishamElShiraida.Data;
using EventRegistrationAPI_HishamElShiraida.DTOs;
using EventRegistrationAPI_HishamElShiraida.Models;
using Microsoft.EntityFrameworkCore;

namespace EventRegistrationAPI_HishamElShiraida.Services
{
    public class EventService : IEventService
    {
        private readonly AppDbContext _context;

        public EventService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EventDto>> GetAllEventsAsync()
        {
            return await _context.Events
                .Select(e => new EventDto
                {
                    EventId = e.EventId,
                    Title = e.Title,
                    Location = e.Location,
                    EventDate = e.EventDate,
                    Capacity = e.Capacity,
                    RegisteredCount = e.Registrations.Count,
                    SpotsLeft = e.Capacity - e.Registrations.Count
                })
                .ToListAsync();
        }

        public async Task<EventDto?> GetEventByIdAsync(int id)
        {
            return await _context.Events
                .Where(e => e.EventId == id)
                .Select(e => new EventDto
                {
                    EventId = e.EventId,
                    Title = e.Title,
                    Location = e.Location,
                    EventDate = e.EventDate,
                    Capacity = e.Capacity,
                    RegisteredCount = e.Registrations.Count,
                    SpotsLeft = e.Capacity - e.Registrations.Count
                })
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<RegistrationDto>> GetRegistrationsForEventAsync(int eventId)
        {
            return await _context.Registrations
                .Where(r => r.EventId == eventId)
                .Select(r => new RegistrationDto
                {
                    RegistrationId = r.RegistrationId,
                    EventTitle = r.Event != null ? r.Event.Title : string.Empty,
                    StudentName = r.StudentName,
                    Email = r.Email,
                    RegisteredOn = r.RegisteredOn
                })
                .ToListAsync();
        }

        public async Task<EventDto> CreateEventAsync(CreateEventDto createEventDto)
        {
            var newEvent = new Event
            {
                Title = createEventDto.Title,
                Location = createEventDto.Location,
                EventDate = createEventDto.EventDate,
                Capacity = createEventDto.Capacity
            };

            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();

            return new EventDto
            {
                EventId = newEvent.EventId,
                Title = newEvent.Title,
                Location = newEvent.Location,
                EventDate = newEvent.EventDate,
                Capacity = newEvent.Capacity,
                RegisteredCount = 0,
                SpotsLeft = newEvent.Capacity
            };
        }

        public async Task<(bool Success, string? ErrorMessage, int? StatusCode, EventDto? Event)> UpdateEventAsync(int id, UpdateEventDto updateEventDto)
        {
            var existingEvent = await _context.Events
                .Include(e => e.Registrations)
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (existingEvent == null)
            {
                return (false, "Event not found.", 404, null);
            }

            if (updateEventDto.Capacity < existingEvent.Registrations.Count)
            {
                return (false, $"Capacity cannot be less than current registered count ({existingEvent.Registrations.Count}).", 400, null);
            }

            existingEvent.Title = updateEventDto.Title;
            existingEvent.Location = updateEventDto.Location;
            existingEvent.EventDate = updateEventDto.EventDate;
            existingEvent.Capacity = updateEventDto.Capacity;

            await _context.SaveChangesAsync();

            var dto = new EventDto
            {
                EventId = existingEvent.EventId,
                Title = existingEvent.Title,
                Location = existingEvent.Location,
                EventDate = existingEvent.EventDate,
                Capacity = existingEvent.Capacity,
                RegisteredCount = existingEvent.Registrations.Count,
                SpotsLeft = existingEvent.Capacity - existingEvent.Registrations.Count
            };

            return (true, null, 200, dto);
        }

        public async Task<bool> DeleteEventAsync(int id)
        {
            var existingEvent = await _context.Events.FindAsync(id);
            if (existingEvent == null)
            {
                return false;
            }

            _context.Events.Remove(existingEvent);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<(bool Success, string? ErrorMessage, int? StatusCode, RegistrationDto? Registration)> RegisterStudentAsync(int eventId, CreateRegistrationDto createRegistrationDto)
        {
            var targetEvent = await _context.Events
                .Include(e => e.Registrations)
                .FirstOrDefaultAsync(e => e.EventId == eventId);

            if (targetEvent == null)
            {
                return (false, "Event not found.", 404, null);
            }

            if (targetEvent.EventDate <= DateTime.Now)
            {
                return (false, "Cannot register for an event that has already occurred.", 400, null);
            }

            if (targetEvent.Registrations.Count >= targetEvent.Capacity)
            {
                return (false, "Event has reached full capacity.", 409, null);
            }

            bool alreadyRegistered = targetEvent.Registrations
                .Any(r => string.Equals(r.Email, createRegistrationDto.Email, StringComparison.OrdinalIgnoreCase));

            if (alreadyRegistered)
            {
                return (false, "This email address is already registered for this event.", 409, null);
            }

            var registration = new Registration
            {
                EventId = eventId,
                StudentName = createRegistrationDto.StudentName,
                Email = createRegistrationDto.Email,
                RegisteredOn = DateTime.Now
            };

            _context.Registrations.Add(registration);
            await _context.SaveChangesAsync();

            var dto = new RegistrationDto
            {
                RegistrationId = registration.RegistrationId,
                EventTitle = targetEvent.Title,
                StudentName = registration.StudentName,
                Email = registration.Email,
                RegisteredOn = registration.RegisteredOn
            };

            return (true, null, 201, dto);
        }

        public async Task<(bool Success, string? ErrorMessage, int? StatusCode)> CancelRegistrationAsync(int eventId, int registrationId)
        {
            var targetEvent = await _context.Events.FindAsync(eventId);
            if (targetEvent == null)
            {
                return (false, "Event not found.", 404);
            }

            var registration = await _context.Registrations
                .FirstOrDefaultAsync(r => r.RegistrationId == registrationId && r.EventId == eventId);

            if (registration == null)
            {
                return (false, "Registration not found for this event.", 404);
            }

            _context.Registrations.Remove(registration);
            await _context.SaveChangesAsync();
            return (true, null, 204);
        }
    }
}
