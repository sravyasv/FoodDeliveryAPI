using FoodDeliveryAPI.Enums;

public class CancelOrderRequest
{
    public CustomerCancellationReason CancellationReason { get; set; }

    public string? OtherReason { get; set; }
}