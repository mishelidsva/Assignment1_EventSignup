using Assignment1_EventSignup.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Assignment1_EventSignup.Data
{
    public static class DbInitializer
    {
        public static void Seed(IServiceProvider serviceProvider)
        {
            using var context = new EventManagerContext(
                serviceProvider.GetRequiredService<DbContextOptions<EventManagerContext>>());

            context.Database.EnsureCreated();

            SeedRolesAndUsers(serviceProvider).Wait();

            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            var organizer = userManager.FindByEmailAsync("organizer@test.com").Result;
            var attendeeUser = userManager.FindByEmailAsync("attendee@test.com").Result;

            if (!context.Events.Any())
            {
                var events = new List<Event>
                {
                    new Event
                    {
                        Title = "Routing Workshop",
                        Description = "Workshop on MVC routing and web app structure.",
                        Date = new DateTime(2026, 3, 17, 5, 56, 0),
                        Location = "Algonquin College - T Building",
                        BannerUrl = "",
                        OrganizerUserId = organizer?.Id,
                        Attendees = new List<Attendee>
                        {
                            new Attendee
                            {
                                Name = "Alice Smith",
                                Email = "alice@example.com"
                            },
                            new Attendee
                            {
                                Name = attendeeUser?.Email ?? "attendee@test.com",
                                Email = attendeeUser?.Email ?? "attendee@test.com",
                                UserId = attendeeUser?.Id
                            }
                        }
                    },
                    new Event
                    {
                        Title = "Tech Conference 2026",
                        Description = "A full-day conference about cloud, AI, and enterprise apps.",
                        Date = new DateTime(2026, 3, 27, 5, 56, 0),
                        Location = "Ottawa Convention Centre",
                        BannerUrl = "",
                        OrganizerUserId = organizer?.Id,
                        Attendees = new List<Attendee>
                        {
                            new Attendee
                            {
                                Name = "Carol Lee",
                                Email = "carol@example.com"
                            }
                        }
                    },
                    new Event
                    {
                        Title = "EF Core Bootcamp",
                        Description = "Learn database-driven app design with Entity Framework Core.",
                        Date = new DateTime(2026, 4, 6, 5, 56, 0),
                        Location = "Online",
                        BannerUrl = "",
                        OrganizerUserId = organizer?.Id,
                        Attendees = new List<Attendee>()
                    }
                };

                context.Events.AddRange(events);
                context.SaveChanges();
            }
        }

        private static async Task SeedRolesAndUsers(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            string[] roles = { "Organizer", "Attendee" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            string organizerEmail = "organizer@test.com";
            string attendeeEmail = "attendee@test.com";
            string password = "Password123!";

            var organizerUser = await userManager.FindByEmailAsync(organizerEmail);
            if (organizerUser == null)
            {
                organizerUser = new IdentityUser
                {
                    UserName = organizerEmail,
                    Email = organizerEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(organizerUser, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(organizerUser, "Organizer");
                }
            }
            else if (!await userManager.IsInRoleAsync(organizerUser, "Organizer"))
            {
                await userManager.AddToRoleAsync(organizerUser, "Organizer");
            }

            var attendeeUser = await userManager.FindByEmailAsync(attendeeEmail);
            if (attendeeUser == null)
            {
                attendeeUser = new IdentityUser
                {
                    UserName = attendeeEmail,
                    Email = attendeeEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(attendeeUser, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(attendeeUser, "Attendee");
                }
            }
            else if (!await userManager.IsInRoleAsync(attendeeUser, "Attendee"))
            {
                await userManager.AddToRoleAsync(attendeeUser, "Attendee");
            }
        }
    }
}