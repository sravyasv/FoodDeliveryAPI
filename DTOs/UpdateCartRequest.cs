using System.ComponentModel.DataAnnotations;

namespace FoodDeliveryAPI.DTOs
{
    public class UpdateCartRequest
    {
        [Required]
        public int CartItemId { get; set; }

        [Required]
        public int Quantity { get; set; }
    }
}