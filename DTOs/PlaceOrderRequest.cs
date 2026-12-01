using System.ComponentModel.DataAnnotations;

namespace FoodDeliveryAPI.DTOs
{
    public class PlaceOrderRequest
    {
        [Required]
        public string PaymentMethod { get; set; } = string.Empty;
    }
}