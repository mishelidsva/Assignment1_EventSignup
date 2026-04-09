using Assignment1_EventSignup.Models;  // Imports Event and Attendee models
using Microsoft.EntityFrameworkCore;  // EF Core functionality

namespace Assignment1_EventSignup.Data
{
    public class EventManagerContext : DbContext  // DbContext class for database operations
    {
        // Constructor that passes options (like connection string) to base DbContext
        public EventManagerContext(DbContextOptions<EventManagerContext> options)
            : base(options)
        {
        }

        // Represents Events table in database
        public DbSet<Event> Events => Set<Event>();

        // Represents Attendees table in database
        public DbSet<Attendee> Attendees => Set<Attendee>();
    }
}