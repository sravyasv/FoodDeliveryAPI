using System.ComponentModel.DataAnnotations;

namespace FoodDeliveryAPI.DTOs
{
    public class CouponCreateRequest
    {
        [Required]
        public string CouponCode { get; set; } = string.Empty;

        [Required]
        public string DiscountType { get; set; } = string.Empty;

        [Required]
        public decimal DiscountValue { get; set; }

        [Required]
        public decimal MinimumOrderAmount { get; set; }

        [Required]
        public decimal MaximumDiscount { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime ExpiryDate { get; set; }
    }
}