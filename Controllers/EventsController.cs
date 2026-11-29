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
    }
}
