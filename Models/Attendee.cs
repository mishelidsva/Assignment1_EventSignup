using System.ComponentModel.DataAnnotations;  // Provides validation attributes like [Key], [Required], etc.

namespace Assignment1_EventSignup.Models
{
    public class Attendee  // Model class representing an attendee
    {
        [Key]  // Marks this property as the primary key
        public string Id { get; set; } = Guid.NewGuid().ToString();  // Unique ID generated automatically

        [Required]  // Field is mandatory
        public string Name { get; set; } = "";  // Attendee name

        [Required]  // Field is mandatory
        [EmailAddress]  // Validates that input is a proper email format
        public string Email { get; set; } = "";  // Attendee email

        public int EventId { get; set; }  // Foreign key referencing Event

        public Event? Event { get; set; }  // Navigation property (links to Event object)
    }
}