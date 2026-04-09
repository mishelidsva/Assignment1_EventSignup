using Assignment1_EventSignup.Models;  // Imports Event and Attendee models
using Microsoft.EntityFrameworkCore;  // EF Core functionality

namespace Assignment1_EventSignup.Data
{
    public static class DbInitializer  // Static class used to seed initial data into database
    {
        public static void Seed(IServiceProvider serviceProvider)  // Method to initialize database data
        {
            // Create database context using dependency injection
            using var context = new EventManagerContext(
                serviceProvider.GetRequiredService<DbContextOptions<EventManagerContext>>());

            context.Database.EnsureCreated();  

            // If there are already events in database, stop seeding
            if (context.Events.Any())
                return;

            // Create list of sample events with attendees
            var events = new List<Event>
            {
                new Event
                {
                    Title = "Routing Workshop",  // Event title
                    Description = "Workshop on MVC routing and web app structure.",  // Description
                    Date = new DateTime(2026, 3, 17, 5, 56, 0),  // Event date and time
                    Location = "Algonquin College - T Building",  // Location
                    BannerUrl = "",  // No image initially

                    // List of attendees for this event
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "Alice Smith", Email = "alice@example.com" },
                        new Attendee { Name = "Bob Jones", Email = "bob@example.com" }
                    }
                },
                new Event
                {
                    Title = "Tech Conference 2026",
                    Description = "A full-day conference about cloud, AI, and enterprise apps.",
                    Date = new DateTime(2026, 3, 27, 5, 56, 0),
                    Location = "Ottawa Convention Centre",
                    BannerUrl = "",

                    // Attendees for this event
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "Carol Lee", Email = "carol@example.com" },
                        new Attendee { Name = "David Kim", Email = "david@example.com" }
                    }
                },
                new Event
                {
                    Title = "EF Core Bootcamp",
                    Description = "Learn database-driven app design with Entity Framework Core.",
                    Date = new DateTime(2026, 4, 6, 5, 56, 0),
                    Location = "Online",
                    BannerUrl = "",

                    // Attendees for this event
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "Emma Brown", Email = "emma@example.com" },
                        new Attendee { Name = "Frank White", Email = "frank@example.com" }
                    }
                }
            };

            context.Events.AddRange(events);  // Add all events to database
            context.SaveChanges();  // Save changes permanently
        }
    }
}