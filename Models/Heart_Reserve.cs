using MongoDB.Bson;
using MongoDB.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Anana_Restaurant.Models
{
    [Collection("reservations")]
    public class Reservation
    {
        public ObjectId Id { get; set; }
        public ObjectId RestaurantId { get; set; }
        public string? RestaurantName { get; set; }

        [Required(ErrorMessage = "Please enter the customer's name")]
        [Display(Name = "Customer Name")]
        public string? CustomerName { get; set; }

        [Required(ErrorMessage = "Please enter the number of guests")]
        [Range(1, 20, ErrorMessage = "Party size must be between 1 and 20")]
        [Display(Name = "Number of People")]
        public int NumberOfPeople { get; set; } = 1;

        [Required(ErrorMessage = "Please select an occasion")]
        [Display(Name = "Occasion")]
        public OccasionType Occasion { get; set; }

        [Required(ErrorMessage = "Please enter a contact number")]
        [Phone(ErrorMessage = "Please enter a valid phone number")]
        [Display(Name = "Mobile Number")]
        public string? MobileNumber { get; set; }

        [Required(ErrorMessage = "The date and time is required to make this reservation")]
        [Display(Name = "Date and Time")]

        // --- THIS IS THE FIX ---
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
        public DateTime date { get; set; }
    }
}