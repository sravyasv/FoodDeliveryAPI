namespace FoodDeliveryAPI.DTOs
{
    public class FeedbackRequest
    {
        public int OrderId { get; set; }
        public int RestaurantRating { get; set; }
        public int DeliveryRating { get; set; }
        public string? Review { get; set; }
    }
}