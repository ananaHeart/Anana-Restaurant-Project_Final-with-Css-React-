using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using Anana_Restaurant.Models;
using Anana_Restaurant.Services;
using Anana_Restaurant.ViewModels;

namespace Anana_Restaurant.Controllers
{
    public class ReservationController : Controller
    {
        private readonly IReservationService _ReservationService;
        private readonly IRestaurantService _RestaurantService;
        public
        ReservationController(IReservationService ReservationService, IRestaurantService
        RestaurantService)
        {
            _ReservationService = ReservationService;
            _RestaurantService = RestaurantService;

        }
        public IActionResult Index()
        {
            ReservationListViewModel
            viewModel = new ReservationListViewModel()
            {
                Reservations = _ReservationService.GetAllReservations()
            };
            return View(viewModel);
        }
        public IActionResult Add(ObjectId
        restaurantId)
        {
            var selectedRestaurant =
            _RestaurantService.GetRestaurantById(restaurantId);
            ReservationAddViewModel
            reservationAddViewModel = new ReservationAddViewModel();

            reservationAddViewModel.Reservation = new Reservation();
            reservationAddViewModel.Reservation.RestaurantId = selectedRestaurant.Id;
            reservationAddViewModel.Reservation.RestaurantName = selectedRestaurant.name;
            reservationAddViewModel.Reservation.date = DateTime.UtcNow;
            return
            View(reservationAddViewModel);
        }
        [HttpPost]
        public IActionResult Add(ReservationAddViewModel reservationAddViewModel)
        {
            // Check if the date is in the past
            if (reservationAddViewModel.Reservation.date < DateTime.Now)
            {
                // Add an error message and return the user to the form
                ModelState.AddModelError("Reservation.date", "You cannot book a reservation in the past.");
                return View(reservationAddViewModel);
            }

            // Check if the rest of the model is valid
            if (!ModelState.IsValid)
            {
                return View(reservationAddViewModel);
            }

            // Create a new Reservation object with all the new fields
            Reservation newReservation = new()
            {
                RestaurantId = reservationAddViewModel.Reservation.RestaurantId,
                RestaurantName = reservationAddViewModel.Reservation.RestaurantName,
                date = reservationAddViewModel.Reservation.date,
                CustomerName = reservationAddViewModel.Reservation.CustomerName,
                NumberOfPeople = reservationAddViewModel.Reservation.NumberOfPeople,
                Occasion = reservationAddViewModel.Reservation.Occasion,
                MobileNumber = reservationAddViewModel.Reservation.MobileNumber
            };

            _ReservationService.AddReservation(newReservation);
            return RedirectToAction("Index");
        }
        public IActionResult Edit(string Id)
        {
            if (string.IsNullOrEmpty(Id))
            {
                return NotFound();
            }

            var selectedReservation = _ReservationService.GetReservationById(new ObjectId(Id));
            if (selectedReservation == null)
            {
                return NotFound();
            }

            // THE FIX: Put the reservation into a ViewModel
            ReservationAddViewModel viewModel = new ReservationAddViewModel()
            {
                Reservation = selectedReservation
            };

            return View(viewModel);
        }
        // POST: /Reservation/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ReservationAddViewModel viewModel)
        {
            var reservation = viewModel.Reservation;

            // Check for past dates
            if (reservation.date < DateTime.Now)
            {
                ModelState.AddModelError("Reservation.date", "You cannot book a reservation in the past.");
                return View(viewModel);
            }

            // Check for other validation errors
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            try
            {
                // Call the service to save the updated reservation
                _ReservationService.EditReservation(reservation);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Updating the reservation failed, please try again! Error: {ex.Message}");
            }

            return View(viewModel);
        }
        public IActionResult Delete(string Id)
        {
            if (Id == null ||
            string.IsNullOrEmpty(Id))
            {
                return NotFound();
            }
            var selectedReservation =
            _ReservationService.GetReservationById(
            new ObjectId(Id));
            return View(selectedReservation);
        }
        [HttpPost]
        public IActionResult
        Delete(Reservation reservation)
        {
            if (reservation.Id == null)
            {
                ViewData["ErrorMessage"] =
                "Deleting the reservation failed, invalid ID!";
                return View();
            }

            try
            {
                _ReservationService.DeleteReservation(reservation);
                TempData["ReservationDeleted"]
                = "Reservation deleted successfully";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewData["ErrorMessage"] =
                $"Deleting the reservation failed, please try again! Error: {ex.Message}";
            }
            var selectedRestaurant =
            _ReservationService.GetReservationById(
            reservation.Id);
            return View(selectedRestaurant);
        }
    }

}