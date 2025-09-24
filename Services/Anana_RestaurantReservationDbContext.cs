using Microsoft.EntityFrameworkCore;
using Anana_Restaurant.Models;

namespace Anana_Restaurant.Services
{
    // This is the correct class declaration. It inherits from DbContext.
    public class Anana_RestaurantReservationDbContext : DbContext
    {
        // 1. These properties belong directly inside the class.
        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<Reservation> Reservations { get; set; }

        // 2. This is the SINGLE, CORRECT constructor.
        public Anana_RestaurantReservationDbContext(DbContextOptions<Anana_RestaurantReservationDbContext> options) : base(options)
        {
        }

        // 3. This method also belongs directly inside the class.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Get a reference to the Restaurant entity's configuration
            var restaurantEntity = modelBuilder.Entity<Restaurant>();

            // --- THIS IS THE FIX ---
            // Explicitly tell the database provider that these properties are optional
            restaurantEntity.Property(r => r.OwnerName).IsRequired(false);
            restaurantEntity.Property(r => r.MobileNumber).IsRequired(false);
            // --- END OF FIX ---

            // The Reservation entity is fine as it is
            modelBuilder.Entity<Reservation>();
        }
    }
}