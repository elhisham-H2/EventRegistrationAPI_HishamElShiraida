using EventRegistrationAPI_HishamElShiraida.Models;
using Microsoft.EntityFrameworkCore;

namespace EventRegistrationAPI_HishamElShiraida.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Event> Events { get; set; }
        public DbSet<Registration> Registrations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Event>().HasData(
                new Event
                {
                    EventId = 1,
                    Title = "Fall 2026 Orientation Kickoff",
                    Location = "Trafalgar Student Centre",
                    EventDate = new DateTime(2026, 9, 5, 10, 0, 0),
                    Capacity = 100
                },
                new Event
                {
                    EventId = 2,
                    Title = "Cloud & AI Career Expo 2027",
                    Location = "HMC Atrium",
                    EventDate = new DateTime(2027, 2, 15, 13, 0, 0),
                    Capacity = 50
                },
                new Event
                {
                    EventId = 3,
                    Title = "VIP Executive Mentorship Roundtable",
                    Location = "Room B204",
                    EventDate = new DateTime(2027, 3, 10, 15, 0, 0),
                    Capacity = 2
                },
                new Event
                {
                    EventId = 4,
                    Title = "Annual Sheridan Hackathon 2027",
                    Location = "SCAET Building",
                    EventDate = new DateTime(2027, 4, 20, 9, 0, 0),
                    Capacity = 120
                }
            );

            modelBuilder.Entity<Registration>().HasData(
                new Registration
                {
                    RegistrationId = 1,
                    EventId = 3,
                    StudentName = "Hisham El-Shiraida",
                    Email = "hisham@sheridancollege.ca",
                    RegisteredOn = new DateTime(2026, 11, 1, 12, 0, 0)
                },
                new Registration
                {
                    RegistrationId = 2,
                    EventId = 3,
                    StudentName = "Omar Alswaitti",
                    Email = "omar@sheridancollege.ca",
                    RegisteredOn = new DateTime(2026, 11, 2, 14, 30, 0)
                },
                new Registration
                {
                    RegistrationId = 3,
                    EventId = 2,
                    StudentName = "Alex Mercer",
                    Email = "alex.mercer@sheridancollege.ca",
                    RegisteredOn = new DateTime(2026, 11, 5, 9, 15, 0)
                }
            );
        }
    }
}
