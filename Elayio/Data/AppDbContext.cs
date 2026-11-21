using Microsoft.EntityFrameworkCore;
using Elayio.Entities;

namespace Elayio.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Apartment> Apartments { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Error> Errors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Προ-συμπλήρωση με 5 Διαμερίσματα
            modelBuilder.Entity<Apartment>().HasData(
                new Apartment { Id = 1, Name = "Elayio Sunset Suite", PricePerNight = 100m, Capacity = 2 },
                new Apartment { Id = 2, Name = "Elayio Sea View Studio", PricePerNight = 80m, Capacity = 2 },
                new Apartment { Id = 3, Name = "Elayio Grand Villa", PricePerNight = 250m, Capacity = 6 },
                new Apartment { Id = 4, Name = "Elayio Garden Villa", PricePerNight = 120m, Capacity = 4 },
                new Apartment { Id = 5, Name = "Elayio Penthouse", PricePerNight = 300m, Capacity = 4 }
            );

            // 2. Προ-συμπλήρωση με 1 Πελάτη
            modelBuilder.Entity<Customer>().HasData(
                new Customer { Id = 1, FirstName = "Γιώργος", LastName = "Παπαδόπουλος", Email = "giorgos@example.com" }
            );
        }
    }
}