using System.ComponentModel.DataAnnotations;

namespace FoodDeliveryAPI.DTOs
{
    public class MenuItemCreateRequest
    {
        [Required]
        public int RestaurantId { get; set; }

        [Required]
        public int CuisineId { get; set; }

        [Required]
        public string ItemName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required]
        public decimal Price { get; set; }

        [Required]
        public string AvailabilityStatus { get; set; } = "Available";

        public string ImageUrl { get; set; } = string.Empty;

    public bool IsVegetarian { get; set; }
    }
}