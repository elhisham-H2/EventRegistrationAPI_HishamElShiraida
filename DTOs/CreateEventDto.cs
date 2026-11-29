using System.ComponentModel.DataAnnotations;

namespace EventRegistrationAPI_HishamElShiraida.DTOs
{
    public class FutureDateAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is DateTime dateTime)
            {
                return dateTime > DateTime.Now;
            }
            return false;
        }
    }

    public class CreateEventDto
    {
        [Required(ErrorMessage = "Event title is required.")]
        [StringLength(100, ErrorMessage = "Event title cannot exceed 100 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Event location is required.")]
        public string Location { get; set; } = string.Empty;

        [FutureDate(ErrorMessage = "Event date must be in the future.")]
        public DateTime EventDate { get; set; }

        [Range(1, 500, ErrorMessage = "Capacity must be between 1 and 500.")]
        public int Capacity { get; set; }
    }
}
