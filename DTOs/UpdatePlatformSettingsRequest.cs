public class UpdatePlatformSettingsRequest
{
    public decimal RestaurantSearchRadius { get; set; }

    public decimal PartnerAssignmentRadius { get; set; }

    public decimal PlatformCommissionPercentage { get; set; }
    public decimal AverageDeliverySpeed { get; set; }
    public decimal BaseDeliveryFee { get; set; }

public decimal DeliveryFeePerKm { get; set; }

public decimal MinimumDeliveryFee { get; set; }

public decimal MaximumDeliveryFee { get; set; }
public decimal PlatformFeePercentage { get; set; }
}