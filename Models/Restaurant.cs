using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodDeliveryAPI.Models
{
    [Table("restaurant")]
    public class Restaurant
    {
        [Key]
        public int RestaurantId { get; set; }

        public int RestaurantOwnerId { get; set; }

        public string RestaurantName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string ContactNumber { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string Pincode { get; set; } = string.Empty;

        public decimal Latitude { get; set; }

        public decimal Longitude { get; set; }

        public int PreparationTime { get; set; }

        public TimeSpan OpeningTime { get; set; }

        public TimeSpan ClosingTime { get; set; }
        public bool IsAcceptingOrders { get; set; } = true;

        public decimal RestaurantRating { get; set; }

        public string ApprovalStatus { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public int TotalRatings { get; set; }
        
    }
}