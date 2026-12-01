
using System.ComponentModel.DataAnnotations;

namespace FoodDeliveryAPI.DTOs
{
    public class MenuItemRatingRequest
{
    public int OrderItemId { get; set; }

    public int Rating { get; set; }
}
}