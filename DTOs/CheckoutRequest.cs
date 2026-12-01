using System.ComponentModel.DataAnnotations;

namespace FoodDeliveryAPI.DTOs
{
    public class CheckoutRequest
    {
        public string? CouponCode { get; set; }

        [Required]
        public string DeliveryAddress { get; set; } = string.Empty;

        [Required]
        public decimal Latitude { get; set; }

        [Required]
        public decimal Longitude { get; set; }

        public decimal TipAmount { get; set; }
    }
}