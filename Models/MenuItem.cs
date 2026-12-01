using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodDeliveryAPI.Models
{
    [Table("menuitem")]
    public class MenuItem
    {
        [Key]
        public int MenuItemId { get; set; }

        public int RestaurantId { get; set; }

        public int CuisineId { get; set; }

        public string ItemName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string AvailabilityStatus { get; set; } = "Available";

        public string ImageUrl { get; set; } = string.Empty;

        public Cuisine? Cuisine { get; set; }
        public bool IsVegetarian { get; set; }
    }
}