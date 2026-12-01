using FoodDeliveryAPI.Enums;

namespace FoodDeliveryAPI.DTOs;

public class ResolveDeliveryIssueRequest
{
    public DeliveryIssueResolution Resolution { get; set; }

    public string? CancellationReason { get; set; }
}