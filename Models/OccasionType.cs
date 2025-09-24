using System.ComponentModel.DataAnnotations;

namespace Anana_Restaurant.Models
{
    public enum OccasionType
    {
        [Display(Name = "Just Dining")]
        JustDining,
        Birthday,
        Anniversary,
        [Display(Name = "Business Meeting")]
        BusinessMeeting,
        Other
    }
}