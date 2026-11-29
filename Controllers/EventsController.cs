using EventRegistrationAPI_HishamElShiraida.DTOs;
using EventRegistrationAPI_HishamElShiraida.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventRegistrationAPI_HishamElShiraida.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _eventService;

        public EventsController(IEventService eventService)
        {
            _eventService = eventService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEvents()
        {
            var events = await _eventService.GetAllEventsAsync();
            return Ok(events);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEventById(int id)
        {
            var ev = await _eventService.GetEventByIdAsync(id);
            if (ev == null)
            {
                return NotFound();
            }
            return Ok(ev);
        }

        [HttpGet("{id}/registrations")]
        public async Task<IActionResult> GetRegistrationsForEvent(int id)
        {
            var ev = await _eventService.GetEventByIdAsync(id);
            if (ev == null)
            {
                return NotFound();
            }

            var registrations = await _eventService.GetRegistrationsForEventAsync(id);
            return Ok(registrations);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEvent([FromBody] CreateEventDto createEventDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var created = await _eventService.CreateEventAsync(createEventDto);
            return CreatedAtAction(nameof(GetEventById), new { id = created.EventId }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEvent(int id, [FromBody] UpdateEventDto updateEventDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _eventService.UpdateEventAsync(id, updateEventDto);

            if (!result.Success)
            {
                return result.StatusCode == 404
                    ? NotFound(new { message = result.ErrorMessage })
                    : BadRequest(new { message = result.ErrorMessage });
            }

            return Ok(result.Event);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            var deleted = await _eventService.DeleteEventAsync(id);
            if (!deleted)
            {
                return NotFound(new { message = "Event not found." });
            }

            return NoContent();
        }

        [HttpPost("{id}/registrations")]
        public async Task<IActionResult> RegisterStudent(int id, [FromBody] CreateRegistrationDto createRegistrationDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _eventService.RegisterStudentAsync(id, createRegistrationDto);

            if (!result.Success)
            {
                return result.StatusCode == 404
                    ? NotFound(new { message = result.ErrorMessage })
                    : result.StatusCode == 409
                        ? Conflict(new { message = result.ErrorMessage })
                        : BadRequest(new { message = result.ErrorMessage });
            }

            return StatusCode(201, result.Registration);
        }

        [HttpDelete("{eventId}/registrations/{registrationId}")]
        public async Task<IActionResult> CancelRegistration(int eventId, int registrationId)
        {
            var result = await _eventService.CancelRegistrationAsync(eventId, registrationId);

            if (!result.Success)
            {
                return NotFound(new { message = result.ErrorMessage });
            }

            return NoContent();
        }
    }
}
