using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodDeliveryAPI.Models
{
    [Table("checkout")]
    public class Checkout
    {
        [Key]
        public int CheckoutId { get; set; }

        public int CustomerId { get; set; }

        public int RestaurantId { get; set; }

        public string DeliveryAddress { get; set; } = string.Empty;

        public decimal Latitude { get; set; }

        public decimal Longitude { get; set; }

        public int? CouponId { get; set; }

        public decimal TipAmount { get; set; }

        public decimal Subtotal { get; set; }

        public decimal DiscountAmount { get; set; }

        public decimal DeliveryFee { get; set; }

        public decimal PlatformFee { get; set; }

        public decimal TotalAmount { get; set; }

        public DateTime EstimatedDeliveryTime { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}