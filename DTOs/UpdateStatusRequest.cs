using System.ComponentModel.DataAnnotations;

namespace FoodDeliveryAPI.DTOs
{
    public class UpdateStatusRequest
    {
        public string Status { get; set; } = string.Empty;
    }
}