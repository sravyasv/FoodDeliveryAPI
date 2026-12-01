using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodDeliveryAPI.Models
{
    [Table("deliverypartner")]
    public class DeliveryPartner
    {
        [Key]
        public int DeliveryPartnerId { get; set; }

        public int UserId { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string ContactNumber { get; set; } = string.Empty;

        public string Area { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string Pincode { get; set; } = string.Empty;

        public decimal Latitude { get; set; }

        public decimal Longitude { get; set; }

        public string VehicleType { get; set; } = string.Empty;

        public string VehicleNumber { get; set; } = string.Empty;

        public string AvailabilityStatus { get; set; } = "Offline";

        public string ApprovalStatus { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; }

        public decimal DeliveryPartnerRating { get; set; }

        public int TotalRatings { get; set; }
    }
}