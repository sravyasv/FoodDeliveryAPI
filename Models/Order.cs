using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodDeliveryAPI.Models
{
    [Table("orders")]
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        public int CustomerId { get; set; }

        public int RestaurantId { get; set; }

        public int? DeliveryPartnerId { get; set; }

        public int? CouponId { get; set; }

        public DateTime OrderDate { get; set; }

        public string DeliveryAddress { get; set; } = string.Empty;

        public decimal Latitude { get; set; }

        public decimal Longitude { get; set; }

        public decimal Subtotal { get; set; }

        public decimal DiscountAmount { get; set; }

        public decimal DeliveryFee { get; set; }

        public decimal TipAmount { get; set; }

        public decimal TotalAmount { get; set; }

        public string PaymentMethod { get; set; } = string.Empty;

        public string PaymentStatus { get; set; } = "Pending";

        public string RestaurantResponse { get; set; } = "Pending";

        public string OrderStatus { get; set; } = "Placed";

        public DateTime EstimatedDeliveryTime { get; set; }

        public int DeliveryOTP { get; set; }

        public string? CancellationReason { get; set; }

        public string? CancelledBy { get; set; }
        public decimal PlatformFee { get; set; }

        public decimal PlatformCommissionPercentage { get; set; }

        public decimal PlatformCommissionAmount { get; set; }

        public decimal RestaurantEarnings { get; set; }
        public decimal DeliveryPartnerEarnings { get; set; }
        public DateTime? RestaurantResponseDeadline { get; set; }
    }
}