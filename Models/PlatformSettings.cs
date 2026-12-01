using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodDeliveryAPI.Models
{
    [Table("PlatformSettings")]
    public class PlatformSettings
    {
        [Key]
        public int PlatformSettingsId { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal RestaurantSearchRadius { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal PartnerAssignmentRadius { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal PlatformCommissionPercentage { get; set; }

        public decimal AverageDeliverySpeed { get; set; }
        public decimal BaseDeliveryFee { get; set; }

        public decimal DeliveryFeePerKm { get; set; }

        public decimal MinimumDeliveryFee { get; set; }

        public decimal MaximumDeliveryFee { get; set; }
        public decimal PlatformFeePercentage { get; set; }
        public int DeliveryPartnerResponseTimeoutMinutes { get; set; }
        public int RestaurantResponseTimeoutMinutes { get; set; }
        public int MinimumDeliveryTimeMinutes { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}