using System.ComponentModel.DataAnnotations;  // Provides validation attributes like [Required]

namespace Assignment1_EventSignup.Models
{
    public class Event  // Model class representing an event
    {
        public int Id { get; set; }  // Primary key (auto-increment by default in EF Core)

        [Required]  // Title is mandatory
        public string Title { get; set; } = "";  // Event title

        public string Description { get; set; } = "";  // Event description (optional)

        [Required]  // Date is mandatory
        public DateTime Date { get; set; }  // Event date and time

        [Required]  // Location is mandatory
        public string Location { get; set; } = "";  // Event location

        public string BannerUrl { get; set; } = "";  // Stores image URL for event banner

        public List<Attendee> Attendees { get; set; } = new();  // Navigation property (one-to-many relationship)
    }
}