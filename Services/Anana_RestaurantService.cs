using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using MongoDB.Driver;
using Anana_Restaurant.Models;

namespace Anana_Restaurant.Services
{
    public class RestaurantService : IRestaurantService
    {
        private readonly Anana_RestaurantReservationDbContext _restaurantDbContext;
        private readonly IReservationService _reservationService; // The new dependency

        // The constructor now asks for BOTH services
        public RestaurantService(Anana_RestaurantReservationDbContext restaurantDbContext, IReservationService reservationService)
        {
            _restaurantDbContext = restaurantDbContext;
            _reservationService = reservationService; // Store the reservation service
        }
        public void AddRestaurant(Restaurant restaurant)
        {
            _restaurantDbContext.Restaurants.Add(restaurant);
            _restaurantDbContext.ChangeTracker.DetectChanges();
            Console.WriteLine(_restaurantDbContext.ChangeTracker
            .DebugView.LongView);
            _restaurantDbContext.SaveChanges();

        }
        public void DeleteRestaurant(Restaurant restaurant)
        {
            // 1. First, delete all the "child" reservations associated with this restaurant.
            _reservationService.DeleteReservationsForRestaurant(restaurant.Id);

            // 2. Now, it's safe to delete the "parent" restaurant itself.
            var restaurantToDelete = _restaurantDbContext.Restaurants
                .FirstOrDefault(c => c.Id == restaurant.Id);

            if (restaurantToDelete != null)
            {
                _restaurantDbContext.Restaurants.Remove(restaurantToDelete);
                _restaurantDbContext.SaveChanges();
            }
            else
            {
                throw new ArgumentException("The restaurant to delete cannot be found.");
            }
        }
        public void EditRestaurant(Restaurant restaurant)
        {
            var restaurantToUpdate = _restaurantDbContext.Restaurants.FirstOrDefault(c => c.Id == restaurant.Id);

            if (restaurantToUpdate != null)
            {
                restaurantToUpdate.name = restaurant.name;
                restaurantToUpdate.cuisine = restaurant.cuisine;
                restaurantToUpdate.OwnerName = restaurant.OwnerName;
                restaurantToUpdate.Location = restaurant.Location;

                // --- THE CHANGE IS HERE ---
                restaurantToUpdate.MobileNumber = restaurant.MobileNumber;

                _restaurantDbContext.Restaurants.Update(restaurantToUpdate);
                _restaurantDbContext.SaveChanges();
            }
            else
            {
                throw new ArgumentException("The restaurant to update cannot be found.");
            }
        }
        public IEnumerable<Restaurant> GetAllRestaurants()
        {
            return
            _restaurantDbContext.Restaurants.OrderByDescending(
            c =>
            c.Id).Take(20).AsNoTracking().AsEnumerable<Restaurant>();
        }
        public Restaurant? GetRestaurantById(ObjectId id)
        {
            return
            _restaurantDbContext.Restaurants.FirstOrDefault(c =>
            c.Id == id);
        }

    }
}