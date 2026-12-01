using System.ComponentModel.DataAnnotations;

namespace FoodDeliveryAPI.DTOs
{
    public class CuisineCreateRequest
    {
        [Required]
        public int RestaurantId { get; set; }

        [Required]
        public string CuisineName { get; set; } = string.Empty;
    }
}