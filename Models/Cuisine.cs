using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodDeliveryAPI.Models
{
    [Table("cuisine")]
    public class Cuisine
    {
        [Key]
        public int CuisineId { get; set; }

        public int RestaurantId { get; set; }

        public string CuisineName { get; set; } = string.Empty;

        public List<MenuItem> MenuItems { get; set; } = new();
    }
}