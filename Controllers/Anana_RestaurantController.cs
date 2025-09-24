using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using Anana_Restaurant.Models;
using Anana_Restaurant.Services;
using Anana_Restaurant.ViewModels;
using Anana_Restaurant.Extensions; // Make sure this is here

namespace Anana_Restaurant.Controllers
{
    public class RestaurantController : Controller
    {
        private readonly IRestaurantService _RestaurantService;

        public RestaurantController(IRestaurantService RestaurantService)
        {
            _RestaurantService = RestaurantService;
        }

        // ... Index, Add, and Edit methods are here ...
        
        public IActionResult Index()
        {
            RestaurantListViewModel viewModel = new()
            {
                Restaurants = _RestaurantService.GetAllRestaurants(),
            };
            return View(viewModel);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Restaurant restaurant)
        {
            if (ModelState.IsValid)
            {
                _RestaurantService.AddRestaurant(restaurant);
                AddActivity($"Added: {restaurant.name}");
                return RedirectToAction("Index");
            }
            return View(restaurant);
        }

        public IActionResult Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }
            var restaurant = _RestaurantService.GetRestaurantById(new ObjectId(id));
            if (restaurant == null)
            {
                return NotFound();
            }
            return View(restaurant);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Restaurant restaurant)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _RestaurantService.EditRestaurant(restaurant);
                    AddActivity($"Edited: {restaurant.name}");
                }
                catch (System.Exception)
                {
                    return View(restaurant);
                }
                return RedirectToAction("Index");
            }
            return View(restaurant);
        }

        // --- THE FIX IS HERE ---

        // GET: /Restaurant/Delete/{some-id}
        // This method shows the confirmation page. Its parameter MUST be lowercase 'id'.
        public IActionResult Delete(string id) 
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var restaurant = _RestaurantService.GetRestaurantById(new ObjectId(id));
            if (restaurant == null)
            {
                return NotFound();
            }
            return View(restaurant);
        }

        // POST: /Restaurant/Delete/{some-id}
        // This method handles the form submission. Its parameter MUST be uppercase 'Id' to match the form input.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(string Id) 
        {
            if (string.IsNullOrEmpty(Id))
            {
                return BadRequest();
            }

            try
            {
                var objectId = new ObjectId(Id);
                var restaurantToDelete = _RestaurantService.GetRestaurantById(objectId);
                if (restaurantToDelete == null)
                {
                    return NotFound();
                }

                _RestaurantService.DeleteRestaurant(restaurantToDelete);
                AddActivity($"Deleted: {restaurantToDelete.name}");
                return RedirectToAction("Index");
            }
            catch (System.Exception)
            {
                return RedirectToAction("Delete", new { id = Id });
            }
        }
        
        // --- END OF FIX ---

        [HttpGet("api/restaurants")]
        public JsonResult GetAllAsJson()
        {
            var restaurants = _RestaurantService.GetAllRestaurants();
            return Json(restaurants);
        }
        
        private void AddActivity(string message)
        {
            var activities = HttpContext.Session.Get<List<string>>("Activities") ?? new List<string>();
            activities.Insert(0, message);
            HttpContext.Session.Set("Activities", activities.Take(5).ToList());
        }
    }
}