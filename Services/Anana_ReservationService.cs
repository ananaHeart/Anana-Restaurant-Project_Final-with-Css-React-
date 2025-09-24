using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using Anana_Restaurant.Models;

namespace Anana_Restaurant.Services
{
    public class ReservationService : IReservationService
    {
        private readonly Anana_RestaurantReservationDbContext _restaurantDbContext;

        public ReservationService(Anana_RestaurantReservationDbContext restaurantDbContext)
        {
            _restaurantDbContext = restaurantDbContext;
        }

        public IEnumerable<Reservation> GetAllReservations()
        {
            // Replaced NotImplementedException with the actual database query
            return _restaurantDbContext.Reservations.OrderByDescending(r => r.date).ToList();
        }

        public Reservation GetReservationById(ObjectId id)
        {
            // Replaced NotImplementedException with the actual database query
            var reservation = _restaurantDbContext.Reservations.FirstOrDefault(r => r.Id == id);
            return reservation ?? throw new ArgumentException("Reservation not found.");
        }

        public void AddReservation(Reservation newReservation)
        {
            var bookedRestaurant = _restaurantDbContext.Restaurants.FirstOrDefault(c => c.Id == newReservation.RestaurantId);
            if (bookedRestaurant == null)
            {
                throw new ArgumentException("The restaurant to be reserved cannot be found.");
            }
            newReservation.RestaurantName = bookedRestaurant.name;
            _restaurantDbContext.Reservations.Add(newReservation);
            _restaurantDbContext.SaveChanges();
        }

        public void EditReservation(Reservation updatedReservation)
        {
            // Replaced NotImplementedException with the actual database logic
            var reservationToUpdate = _restaurantDbContext.Reservations.FirstOrDefault(r => r.Id == updatedReservation.Id);
            if (reservationToUpdate != null)
            {
                reservationToUpdate.date = updatedReservation.date;
                // Add any other fields you want to be editable
                _restaurantDbContext.Reservations.Update(reservationToUpdate);
                _restaurantDbContext.SaveChanges();
            }
            else
            {
                throw new ArgumentException("The reservation to update cannot be found.");
            }
        }

        public void DeleteReservation(Reservation reservation)
        {
            var reservationToDelete = _restaurantDbContext.Reservations.FirstOrDefault(b => b.Id == reservation.Id);
            if (reservationToDelete != null)
            {
                _restaurantDbContext.Reservations.Remove(reservationToDelete);
                _restaurantDbContext.SaveChanges();
            }
            else
            {
                throw new ArgumentException("The reservation to delete cannot be found.");
            }
        }

        // This is inside your ReservationService class

        public void DeleteReservationsForRestaurant(ObjectId restaurantId)
        {
            // 1. Find all reservations that match the restaurant's ID
            var reservationsToDelete = _restaurantDbContext.Reservations
                .Where(r => r.RestaurantId == restaurantId)
                .ToList();

            // 2. If any were found, remove them all at once
            if (reservationsToDelete.Any())
            {
                _restaurantDbContext.Reservations.RemoveRange(reservationsToDelete);
                _restaurantDbContext.SaveChanges();
            }
        }
    }
}