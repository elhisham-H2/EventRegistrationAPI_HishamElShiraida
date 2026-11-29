using System.ComponentModel.DataAnnotations;

namespace EventRegistrationAPI_HishamElShiraida.DTOs
{
    public class CreateRegistrationDto
    {
        [Required]
        public string StudentName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
