namespace FoodDeliveryAPI.Enums
{
public enum IssueType
{
    // Customer
    OrderNotReceived,
    MissingItem,
    WrongItem,
    FoodQuality,
    FoodSafety,
    LateDelivery,
    PaymentIssue,
    RefundIssue,
    CouponIssue,

    // Restaurant Owner
    OrderCancellation,
    SettlementIssue,
    CustomerIssue,
    DeliveryPartnerIssue,
    MenuIssue,

    // Delivery Partner
    CustomerUnavailable,
    IncorrectAddress,
    RestaurantPickupIssue,
    UnableToDeliver,
    CustomerBehaviour,
    VehicleIssue,

    // General
    TechnicalIssue,
    Other
}

public enum SupportIssueStatus
{
    Open,
    InProgress,
    Resolved,
    Rejected
}

public enum SupportIssuePriority
{
    Low,
    Medium,
    High,
    Critical
}
}