using MongoDB.Bson;
using MongoDB.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Anana_Restaurant.Models
{
    [Collection("restaurants")]    
    public class Restaurant
    {
        public ObjectId Id { get; set; }

        [Required(ErrorMessage = "You must provide a name")]
        [Display(Name = "Restaurant Name")]
        public string? name { get; set; }

        [Required(ErrorMessage = "You must add a cuisine type")]
        [Display(Name = "Cuisine")]
        public string? cuisine { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Please enter the owner's name")]
        [Display(Name = "Owner Name")]
        public string? OwnerName { get; set; }

        [Required(ErrorMessage = "You must add the location")]
        [Display(Name = "Location")]
        public string? Location { get; set; }

        // --- THE FIX IS HERE ---
        
        [Required(AllowEmptyStrings = false, ErrorMessage = "Please enter a contact number")]
        [Phone(ErrorMessage = "Please enter a valid phone number")]
        [Display(Name = "Mobile Number")]
        public string? MobileNumber { get; set; } // Changed to string? and updated [Required]
    }
}