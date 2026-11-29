using EventRegistrationAPI_HishamElShiraida.DTOs;
using EventRegistrationAPI_HishamElShiraida.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventRegistrationAPI_HishamElShiraida.Controllers
{
    [ApiController]
    public class RegistrationsController : ControllerBase
    {
        private readonly IRegistrationService _registrationService;

        public RegistrationsController(IRegistrationService registrationService)
        {
            _registrationService = registrationService;
        }

        [HttpPost("api/events/{id}/registrations")]
        public async Task<IActionResult> RegisterForEvent(int id, [FromBody] CreateRegistrationDto createRegistrationDto)
        {
            var result = await _registrationService.RegisterForEventAsync(id, createRegistrationDto);

            if (!result.Success)
            {
                return result.StatusCode switch
                {
                    404 => NotFound(new { message = result.ErrorMessage }),
                    409 => Conflict(new { message = result.ErrorMessage }),
                    _ => BadRequest(new { message = result.ErrorMessage })
                };
            }

            return StatusCode(201, result.Registration);
        }

        [HttpDelete("api/registrations/{id}")]
        public async Task<IActionResult> DeleteRegistration(int id)
        {
            var deleted = await _registrationService.DeleteRegistrationAsync(id);
            if (!deleted)
            {
                return NotFound(new { message = "Registration not found." });
            }

            return NoContent();
        }
    }
}
