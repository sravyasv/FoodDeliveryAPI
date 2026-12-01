using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodDeliveryAPI.Models
{
    [Table("deliveryassignment")]
    public class DeliveryAssignment
    {
        [Key]
        public int AssignmentId { get; set; }

        public int OrderId { get; set; }

        public int DeliveryPartnerId { get; set; }

        public string AssignmentStatus { get; set; } = "Assigned";

        public DateTime AssignedAt { get; set; }

        public DateTime? RespondedAt { get; set; }
        public string? CancellationReason { get; set; }
        public string? CancelledBy { get; set; }
        public DateTime? CancelledAt { get; set; }
        public DateTime? ResponseDeadline { get; set; }

    }
}