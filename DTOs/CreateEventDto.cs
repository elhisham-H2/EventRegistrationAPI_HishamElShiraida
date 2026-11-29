using System.ComponentModel.DataAnnotations;

namespace EventRegistrationAPI_HishamElShiraida.DTOs
{
    public class CreateEventDto
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        public DateTime EventDate { get; set; }

        [Range(1, 500)]
        public int Capacity { get; set; }
    }
}
