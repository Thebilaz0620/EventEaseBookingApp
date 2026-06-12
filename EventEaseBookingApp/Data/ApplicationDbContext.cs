using EventEaseBookingApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EventEaseBookingApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
          DbContextOptions<ApplicationDbContext> options)
          : base(options)
        {
        }

        public DbSet<Venues> Venues { get; set; }
        public DbSet<Events> Events { get; set; }
        public DbSet<Bookings> Bookings { get; set; }
        public DbSet<EventType> EventTypes { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<EventType>().HasData(

                new EventType
                {
                    EventTypeId = 1,
                    TypeName = "Conference"
                },

                new EventType
                {
                    EventTypeId = 2,
                    TypeName = "Wedding"
                },

                new EventType
                {
                    EventTypeId = 3,
                    TypeName = "Concert"
                },

                new EventType
                {
                    EventTypeId = 4,
                    TypeName = "Workshop"
                }
            );
        }
    }
}

