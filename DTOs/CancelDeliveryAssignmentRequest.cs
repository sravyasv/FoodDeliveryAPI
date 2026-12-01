using FoodDeliveryAPI.Enums;
public class CancelDeliveryAssignmentRequest
{
    public DeliveryPartnerCancellationReason CancellationReason { get; set; }

    public string? OtherReason { get; set; }
}