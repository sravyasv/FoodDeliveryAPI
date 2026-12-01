using FoodDeliveryAPI.Enums;
public class ReportSupportIssueRequest
{
    public IssueType IssueType { get; set; }

    public string Description { get; set; } = string.Empty;
}
