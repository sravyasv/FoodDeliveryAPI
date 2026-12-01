using System.ComponentModel.DataAnnotations;

namespace FoodDeliveryAPI.DTOs
{
    public class AddToCartRequest
    {
        [Required]
        public int RestaurantId { get; set; }

        [Required]
        public int MenuItemId { get; set; }

        [Required]
        public int Quantity { get; set; }
    }
}