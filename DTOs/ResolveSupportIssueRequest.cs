using FoodDeliveryAPI.Enums;
public class ResolveSupportIssueRequest
{
    public ResolutionType ResolutionType { get; set; }

    public string Resolution { get; set; } = string.Empty;
}