using EventRegistrationAPI_HishamElShiraida.Data;
using EventRegistrationAPI_HishamElShiraida.DTOs;
using EventRegistrationAPI_HishamElShiraida.Models;
using Microsoft.EntityFrameworkCore;

namespace EventRegistrationAPI_HishamElShiraida.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly AppDbContext _context;

        public RegistrationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(bool Success, string? ErrorMessage, int? StatusCode, RegistrationDto? Registration)> RegisterForEventAsync(int eventId, CreateRegistrationDto createRegistrationDto)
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
                return (false, "Registration is closed for past events.", 400, null);
            }

            bool duplicateEmail = targetEvent.Registrations
                .Any(r => string.Equals(r.Email, createRegistrationDto.Email, StringComparison.OrdinalIgnoreCase));

            if (duplicateEmail)
            {
                return (false, "This email is already registered for this event.", 409, null);
            }

            if (targetEvent.Registrations.Count >= targetEvent.Capacity)
            {
                return (false, "This event is full.", 409, null);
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

        public async Task<bool> DeleteRegistrationAsync(int registrationId)
        {
            var registration = await _context.Registrations.FindAsync(registrationId);
            if (registration == null)
            {
                return false;
            }

            _context.Registrations.Remove(registration);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}