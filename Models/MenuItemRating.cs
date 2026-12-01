using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodDeliveryAPI.Models
{
    [Table("menuitemrating")]
    public class MenuItemRating
    {
        [Key]
        public int MenuItemRatingId { get; set; }

        public int OrderItemId { get; set; }

        public int CustomerId { get; set; }

        public int Rating { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}