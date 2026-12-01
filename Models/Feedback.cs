using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodDeliveryAPI.Models
{
    [Table("feedback")]
    public class Feedback
    {
        [Key]
        public int FeedbackId { get; set; }

        public int OrderId { get; set; }

        public int CustomerId { get; set; }

        public int RestaurantId { get; set; }

        public int DeliveryPartnerId { get; set; }

        public int RestaurantRating { get; set; }

        public int DeliveryRating { get; set; }

        public string? Review { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}