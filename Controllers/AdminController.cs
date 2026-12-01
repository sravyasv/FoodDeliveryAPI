using FoodDeliveryAPI.Data;
using FoodDeliveryAPI.DTOs;
using FoodDeliveryAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FoodDeliveryAPI.Services.Interfaces;
using FoodDeliveryAPI.Enums;
using FoodDeliveryAPI.Services;
namespace FoodDeliveryAPI.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly FoodDeliveryDbContext _context;
        private readonly IEmailService _emailService;
        private readonly AuditLogService _auditLogService;

        public AdminController(FoodDeliveryDbContext context,IEmailService emailService,AuditLogService auditLogService)
        {
            _context = context;

            
            _emailService = emailService;
            _auditLogService = auditLogService;
        }

// ADMIN DASHBOARD

[HttpGet("dashboard")]
public async Task<IActionResult> GetDashboard()
{
    var today = DateTime.Today;

    // Users
    int totalCustomers = await _context.Customers.CountAsync();

    int totalRestaurantOwners = await _context.RestaurantOwners.CountAsync();

    int totalDeliveryPartners = await _context.DeliveryPartners.CountAsync();

    // Restaurants
    int totalRestaurants = await _context.Restaurants.CountAsync();

    int approvedRestaurants = await _context.Restaurants
        .CountAsync(r => r.ApprovalStatus == "Approved");

    int pendingRestaurantApprovals = await _context.Restaurants
        .CountAsync(r => r.ApprovalStatus == "Pending");

    int rejectedRestaurants = await _context.Restaurants
        .CountAsync(r => r.ApprovalStatus == "Rejected");

    // Delivery Partners
    int approvedPartners = await _context.DeliveryPartners
        .CountAsync(d => d.ApprovalStatus == "Approved");

    int pendingPartnerApprovals = await _context.DeliveryPartners
        .CountAsync(d => d.ApprovalStatus == "Pending");

    int rejectedPartners = await _context.DeliveryPartners
        .CountAsync(d => d.ApprovalStatus == "Rejected");

    int availablePartners = await _context.DeliveryPartners
        .CountAsync(d => d.AvailabilityStatus == "Available");

    int busyPartners = await _context.DeliveryPartners
        .CountAsync(d => d.AvailabilityStatus == "Busy");

    int offlinePartners = await _context.DeliveryPartners
        .CountAsync(d => d.AvailabilityStatus == "Offline");

    // All Orders
    var allOrders = await _context.Orders.ToListAsync();

    // Delivered Orders Only (for earnings)
    var deliveredOrdersList = allOrders
        .Where(o => o.OrderStatus == "Delivered")
        .ToList();

    // Today's Orders
    var todayOrders = allOrders
        .Where(o => o.OrderDate.Date == today)
        .ToList();

    // Today's Delivered Orders
    var todayDeliveredOrders = deliveredOrdersList
        .Where(o => o.OrderDate.Date == today)
        .ToList();

    // Today's Statistics
    int todayOrderCount = todayOrders.Count;

    decimal todayPlatformFees =
        todayDeliveredOrders.Sum(o => o.PlatformFee);

    decimal todayPlatformCommission =
        todayDeliveredOrders.Sum(o => o.PlatformCommissionAmount);

    decimal todayPlatformEarnings =
        todayPlatformFees + todayPlatformCommission;

    // Overall Statistics
    int totalOrders = allOrders.Count;

    decimal totalPlatformFees =
        deliveredOrdersList.Sum(o => o.PlatformFee);

    decimal totalPlatformCommission =
        deliveredOrdersList.Sum(o => o.PlatformCommissionAmount);

    decimal totalPlatformEarnings =
        totalPlatformFees + totalPlatformCommission;

    // Order Status
    int placedOrders =
        allOrders.Count(o => o.OrderStatus == "Placed");

    int preparingOrders =
        allOrders.Count(o => o.OrderStatus == "Preparing");

    int readyForPickup =
        allOrders.Count(o => o.OrderStatus == "ReadyForPickup");

    int outForDelivery =
        allOrders.Count(o => o.OrderStatus == "OutForDelivery");

    int deliveredOrders =
        allOrders.Count(o => o.OrderStatus == "Delivered");

    int cancelledOrders =
        allOrders.Count(o => o.OrderStatus == "Cancelled");

    return Ok(new
    {
        Success = true,

        // Users
        TotalCustomers = totalCustomers,
        TotalRestaurantOwners = totalRestaurantOwners,
        TotalDeliveryPartners = totalDeliveryPartners,

        // Restaurants
        TotalRestaurants = totalRestaurants,
        ApprovedRestaurants = approvedRestaurants,
        PendingRestaurantApprovals = pendingRestaurantApprovals,
        RejectedRestaurants = rejectedRestaurants,

        // Delivery Partners
        ApprovedPartners = approvedPartners,
        PendingPartnerApprovals = pendingPartnerApprovals,
        RejectedPartners = rejectedPartners,
        AvailablePartners = availablePartners,
        BusyPartners = busyPartners,
        OfflinePartners = offlinePartners,

        // Orders
        TodayOrders = todayOrderCount,
        TotalOrders = totalOrders,

        PlacedOrders = placedOrders,
        PreparingOrders = preparingOrders,
        ReadyForPickup = readyForPickup,
        OutForDelivery = outForDelivery,
        DeliveredOrders = deliveredOrders,
        CancelledOrders = cancelledOrders,

        // Revenue (Delivered Orders Only)
        TodayPlatformFees = todayPlatformFees,
        TodayPlatformCommission = todayPlatformCommission,
        TodayPlatformEarnings = todayPlatformEarnings,

        TotalPlatformFees = totalPlatformFees,
        TotalPlatformCommission = totalPlatformCommission,
        TotalPlatformEarnings = totalPlatformEarnings
    });
}

 //  RESTAURANT APPROVAL 

        [HttpGet("restaurants/pending-approval")]
        public async Task<IActionResult> GetPendingRestaurants()
        {
            var restaurants = await _context.Restaurants
                .Where(r => r.ApprovalStatus == "Pending")
                .ToListAsync();

            return Ok(restaurants);
        }

        [HttpPut("restaurants/{id}/approve")]
        public async Task<IActionResult> ApproveRestaurant(int id)
        {
            var restaurant = await _context.Restaurants
                .FirstOrDefaultAsync(r => r.RestaurantId == id);

            if (restaurant == null)
            {
                return NotFound(new
                {
                    Success = false,
                    Message = "Restaurant not found."
                });
            }

            if (restaurant.ApprovalStatus == "Approved")
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Restaurant is already approved."
                });
            }

            restaurant.ApprovalStatus = "Approved";
            restaurant.IsActive = true;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Success = true,
                Message = "Restaurant approved successfully."
            });
        }

        [HttpPut("restaurants/{id}/reject")]
        public async Task<IActionResult> RejectRestaurant(int id)
        {
            var restaurant = await _context.Restaurants
                .FirstOrDefaultAsync(r => r.RestaurantId == id);

            if (restaurant == null)
            {
                return NotFound(new
                {
                    Success = false,
                    Message = "Restaurant not found."
                });
            }

            if (restaurant.ApprovalStatus == "Rejected")
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Restaurant is already rejected."
                });
            }

            restaurant.ApprovalStatus = "Rejected";
            restaurant.IsActive = false;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Success = true,
                Message = "Restaurant rejected successfully."
            });
        }


//Orders
[HttpGet("orders")]
public async Task<IActionResult> GetOrders(int? orderId,string? status,string? city,int? customerId,int? restaurantId, int? deliveryPartnerId)
{
    var orders = await _context.Orders.ToListAsync();

    if (orderId.HasValue)
    {
        orders = orders
            .Where(o => o.OrderId == orderId.Value)
            .ToList();
    }

    if (!string.IsNullOrWhiteSpace(status))
    {
        status = status.Trim().ToLower();

        orders = orders
            .Where(o => o.OrderStatus.ToLower() == status)
            .ToList();
    }

    if (customerId.HasValue)
    {
        orders = orders
            .Where(o => o.CustomerId == customerId.Value)
            .ToList();
    }

    if (restaurantId.HasValue)
    {
        orders = orders
            .Where(o => o.RestaurantId == restaurantId.Value)
            .ToList();
    }

    var result = new List<object>();

    foreach (var order in orders)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.CustomerId == order.CustomerId);

        var restaurant = await _context.Restaurants
            .FirstOrDefaultAsync(r => r.RestaurantId == order.RestaurantId);

        if (!string.IsNullOrWhiteSpace(city))
        {
            if (restaurant == null ||
                !restaurant.City.Equals(city, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }
        }

        var assignment = await _context.DeliveryAssignments
            .Where(a => a.OrderId == order.OrderId)
            .OrderByDescending(a => a.AssignedAt)
            .FirstOrDefaultAsync();

        DeliveryPartner? partner = null;

        if (assignment != null)
        {
            partner = await _context.DeliveryPartners
                .FirstOrDefaultAsync(p => p.DeliveryPartnerId == assignment.DeliveryPartnerId);
        }

        if (deliveryPartnerId.HasValue)
        {
            if (partner == null ||
                partner.DeliveryPartnerId != deliveryPartnerId.Value)
            {
                continue;
            }
        }

        result.Add(new
        {
            order.OrderId,

            order.CustomerId,
            CustomerName = customer == null
                ? null
                : customer.FirstName + " " + customer.LastName,

            order.RestaurantId,
            RestaurantName = restaurant == null
                ? null
                : restaurant.RestaurantName,

            DeliveryPartnerId = partner?.DeliveryPartnerId,
            DeliveryPartnerName = partner == null
                ? "Not Assigned"
                : partner.FirstName + " " + partner.LastName,

            RestaurantCity = restaurant?.City,

            order.DeliveryAddress,

            order.TotalAmount,
            order.DeliveryFee,

            order.PlatformCommissionPercentage,
            order.PlatformCommissionAmount,
            order.RestaurantEarnings,

            order.PaymentMethod,
            order.PaymentStatus,

            order.RestaurantResponse,
            order.OrderStatus,

            order.OrderDate,
            order.EstimatedDeliveryTime
        });
    }

    return Ok(new
    {
        Success = true,
        TotalOrders = result.Count,
        Orders = result
    });
}


// Get Complete Order Details
[HttpGet("orders/{orderId}")]
public async Task<IActionResult> GetOrderDetails(int orderId)
{
    var order = await _context.Orders
        .FirstOrDefaultAsync(o => o.OrderId == orderId);

    if (order == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Order not found."
        });
    }

    var customer = await _context.Customers
        .FirstOrDefaultAsync(c => c.CustomerId == order.CustomerId);

    var restaurant = await _context.Restaurants
        .FirstOrDefaultAsync(r => r.RestaurantId == order.RestaurantId);

    var orderItems = await _context.OrderItems
        .Where(oi => oi.OrderId == order.OrderId)
        .Join(
            _context.MenuItems,
            oi => oi.MenuItemId,
            mi => mi.MenuItemId,
            (oi, mi) => new
            {
                oi.MenuItemId,
                ItemName = mi.ItemName,
                oi.Quantity,
                mi.Price,
                ItemTotal = mi.Price * oi.Quantity
            })
        .ToListAsync();

    var assignments = await _context.DeliveryAssignments
        .Where(a => a.OrderId == order.OrderId)
        .OrderBy(a => a.AssignedAt)
        .ToListAsync();

    var assignmentDetails = new List<object>();

    foreach (var assignment in assignments)
    {
        var partner = await _context.DeliveryPartners
            .FirstOrDefaultAsync(p =>
                p.DeliveryPartnerId == assignment.DeliveryPartnerId);

        assignmentDetails.Add(new
        {
            assignment.AssignmentId,
            assignment.DeliveryPartnerId,

            DeliveryPartnerName = partner == null
                ? "Unknown"
                : partner.FirstName + " " + partner.LastName,

            assignment.AssignmentStatus,
            assignment.AssignedAt,
            assignment.RespondedAt

        });
    }

    return Ok(new
    {
        Success = true,

        Order = new
        {
            order.OrderId,

            Customer = new
            {
                order.CustomerId,
                Name = customer == null
                    ? null
                    : customer.FirstName + " " + customer.LastName,
                ContactNumber = customer?.ContactNumber
            },

            Restaurant = new
            {
                order.RestaurantId,
                Name = restaurant?.RestaurantName,
                City = restaurant?.City
            },

            Items = orderItems,

            order.DeliveryAddress,

            order.TotalAmount,
            order.DeliveryFee,

            order.PlatformCommissionPercentage,
            order.PlatformCommissionAmount,
            order.RestaurantEarnings,

            order.PaymentMethod,
            order.PaymentStatus,

            order.RestaurantResponse,
            order.OrderStatus,

            order.OrderDate,
            order.EstimatedDeliveryTime,

            order.CancelledBy,
            order.CancellationReason,

            DeliveryAssignments = assignmentDetails
        }
    });
}

//DELIVERY PARTNER APPROVAL 

        [HttpGet("deliverypartners/pending-approval")]
        public async Task<IActionResult> GetPendingDeliveryPartners()
        {
            var partners = await _context.DeliveryPartners
                .Where(d => d.ApprovalStatus == "Pending")
                .Select(d => new
                {
                    d.DeliveryPartnerId,
                    d.FirstName,
                    d.LastName,
                    d.ContactNumber,
                    d.City,
                    d.VehicleType,
                    d.VehicleNumber,
                    d.ApprovalStatus
                })
                .ToListAsync();

            return Ok(partners);
        }

        [HttpPut("deliverypartners/{id}/approve")]
        public async Task<IActionResult> ApproveDeliveryPartner(int id)
        {
            var partner = await _context.DeliveryPartners
                .FirstOrDefaultAsync(d => d.DeliveryPartnerId == id);

            if (partner == null)
            {
                return NotFound(new
                {
                    Success = false,
                    Message = "Delivery partner not found."
                });
            }

            if (partner.ApprovalStatus == "Approved")
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Delivery partner is already approved."
                });
            }

            partner.ApprovalStatus = "Approved";
            partner.AvailabilityStatus = "Available";

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Success = true,
                Message = "Delivery partner approved successfully."
            });
        }

        [HttpPut("deliverypartners/{id}/reject")]
        public async Task<IActionResult> RejectDeliveryPartner(int id)
        {
            var partner = await _context.DeliveryPartners
                .FirstOrDefaultAsync(d => d.DeliveryPartnerId == id);

            if (partner == null)
            {
                return NotFound(new
                {
                    Success = false,
                    Message = "Delivery partner not found."
                });
            }

            if (partner.ApprovalStatus == "Rejected")
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Delivery partner is already rejected."
                });
            }

            partner.ApprovalStatus = "Rejected";
            partner.AvailabilityStatus = "Offline";

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Success = true,
                Message = "Delivery partner rejected successfully."
            });
        }
    
//ADD COUPON
        [HttpPost("coupons")]
        public async Task<IActionResult> CreateCoupon(CouponCreateRequest request)
{
    var existingCoupon = await _context.Coupons
        .FirstOrDefaultAsync(c =>
            c.CouponCode == request.CouponCode);

    if (existingCoupon != null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Coupon code already exists."
        });
    }

    Coupon coupon = new Coupon
    {
        CouponCode = request.CouponCode,
        DiscountType = request.DiscountType,
        DiscountValue = request.DiscountValue,
        MinimumOrderAmount = request.MinimumOrderAmount,
        MaximumDiscount = request.MaximumDiscount,
        StartDate = request.StartDate,
        ExpiryDate = request.ExpiryDate,
        IsActive = true
    };

    _context.Coupons.Add(coupon);
    await _context.SaveChangesAsync();

    return Ok(new
    {
        Success = true,
        Message = "Coupon created successfully."
    });
}

    // View coupons   
        [HttpGet("coupons")]        
        public async Task<IActionResult> GetCoupons()
{
    var coupons = await _context.Coupons
        .Select(c => new
        {
            c.CouponId,
            c.CouponCode,
            c.DiscountType,
            c.DiscountValue,
            c.MinimumOrderAmount,
            c.MaximumDiscount,
            c.StartDate,
            c.ExpiryDate,
            c.IsActive
        })
        .ToListAsync();

    return Ok(coupons);
}

    //DEACTIVATE COUPON
    [HttpPut("coupons/{id}/deactivate")]
    public async Task<IActionResult> DeactivateCoupon(int id)
{
    var coupon = await _context.Coupons
        .FirstOrDefaultAsync(c => c.CouponId == id);

    if (coupon == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Coupon not found."
        });
    }

    if (!coupon.IsActive)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Coupon is already inactive."
        });
    }

    coupon.IsActive = false;

    await _context.SaveChangesAsync();
    var adminUserId = int.Parse(User.FindFirst("UserId")!.Value);

await _auditLogService.LogAsync(
    adminUserId,
    "Deactivate",
    "Coupon",
    coupon.CouponId,
    $"Coupon '{coupon.CouponCode}' was deactivated by admin."
);

    return Ok(new
    {
        Success = true,
        Message = "Coupon deactivated successfully."
    });
}

    //ACTIVATE COUPON
    [HttpPut("coupons/{id}/activate")]
    public async Task<IActionResult> ActivateCoupon(int id)
{
    var coupon = await _context.Coupons
        .FirstOrDefaultAsync(c => c.CouponId == id);

    if (coupon == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Coupon not found."
        });
    }

    if (coupon.IsActive)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Coupon is already active."
        });
    }

    if (coupon.ExpiryDate < DateTime.Now)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Coupon has already expired and cannot be activated."
        });
    }

    coupon.IsActive = true;

    await _context.SaveChangesAsync();
    var adminUserId = int.Parse(User.FindFirst("UserId")!.Value);

await _auditLogService.LogAsync(
    adminUserId,
    "Activate",
    "Coupon",
    coupon.CouponId,
    $"Coupon '{coupon.CouponCode}' was activated by admin."
);

    return Ok(new
    {
        Success = true,
        Message = "Coupon activated successfully."
    });
}
    

// User Management
[HttpGet("users")]
public async Task<IActionResult> GetUsers(
    int? userId,
    string? role,
    bool? isActive)
{
    var query = _context.Users.AsQueryable();

    if (userId.HasValue)
    {
        query = query.Where(u => u.UserId == userId.Value);
    }

    if (!string.IsNullOrWhiteSpace(role))
    {
        role = role.Trim();

        query = query.Where(u => u.Role == role);
    }

    if (isActive.HasValue)
    {
        query = query.Where(u => u.IsActive == isActive.Value);
    }

    var users = await query
        .Select(u => new
        {
            u.UserId,
            u.Email,
            u.Role,
            u.IsActive,
            u.CreatedAt
        })
        .ToListAsync();

    return Ok(new
    {
        Success = true,
        TotalUsers = users.Count,
        Users = users
    });
}

// Get Nearby Restaurants
[HttpGet("restaurants/nearby")]
public async Task<IActionResult> GetNearbyRestaurants(decimal latitude, decimal longitude)
{
    var platformSettings = await _context.PlatformSettings.FirstOrDefaultAsync();

    if (platformSettings == null)
    {
        return StatusCode(500, new
        {
            Success = false,
            Message = "Platform settings not found."
        });
    }

    double restaurantRadius = Convert.ToDouble(platformSettings.RestaurantSearchRadius);

    var restaurants = await _context.Restaurants
        .Where(r => r.ApprovalStatus == "Approved")
        .ToListAsync();

    var result = restaurants
        .Select(r => new
        {
            r.RestaurantId,
            r.RestaurantName,
            r.Location,
            r.City,
            r.ContactNumber,
            r.RestaurantRating,
            r.OpeningTime,
            r.ClosingTime,

            DistanceInKm = Math.Round(
                CalculateDistance(
                    latitude,
                    longitude,
                    r.Latitude,
                    r.Longitude),
                2)
        })
        .Where(r => r.DistanceInKm <= restaurantRadius)
        .OrderBy(r => r.DistanceInKm)
        .ToList();

    return Ok(new
    {
        Success = true,
        Radius = restaurantRadius,
        TotalRestaurants = result.Count,
        Restaurants = result
    });
}

//Get restaurants 
[HttpGet("restaurants")]
public async Task<IActionResult> GetRestaurants(
    int? restaurantId,
    string? restaurantName,
    string? city)
{
    var restaurants = await _context.Restaurants.ToListAsync();

    if (restaurantId.HasValue)
    {
        restaurants = restaurants
            .Where(r => r.RestaurantId == restaurantId.Value)
            .ToList();
    }

    if (!string.IsNullOrWhiteSpace(restaurantName))
    {
        restaurantName = restaurantName.Trim().ToLower();

        restaurants = restaurants
            .Where(r => r.RestaurantName.ToLower().Contains(restaurantName))
            .ToList();
    }

    if (!string.IsNullOrWhiteSpace(city))
    {
        city = city.Trim().ToLower();

        restaurants = restaurants
            .Where(r => r.City.ToLower().Contains(city))
            .ToList();
    }

    var result = restaurants.Select(r => new
    {
        r.RestaurantId,
        r.RestaurantOwnerId,
        r.RestaurantName,
        r.Location,
        r.City,
        r.Pincode,
        r.ContactNumber,
        r.Email,
        r.RestaurantRating,
        r.TotalRatings,
        r.ApprovalStatus,
        r.OpeningTime,
        r.ClosingTime,
        r.PreparationTime,
        r.Latitude,
        r.Longitude,
        r.CreatedAt
    }).ToList();

    return Ok(new
    {
        Success = true,
        TotalRestaurants = result.Count,
        Restaurants = result
    });
}


//Nearby delivery partners
[HttpGet("deliverypartners/nearby")]
public async Task<IActionResult> GetNearbyDeliveryPartners(decimal latitude,decimal longitude)
{
    var platformSettings = await _context.PlatformSettings.FirstOrDefaultAsync();

    if (platformSettings == null)
    {
        return StatusCode(500, new
        {
            Success = false,
            Message = "Platform settings not found."
        });
    }

    double partnerRadius = Convert.ToDouble(platformSettings.PartnerAssignmentRadius);

    var partners = await _context.DeliveryPartners
        .Where(p => p.ApprovalStatus == "Approved")
        .ToListAsync();

    var result = partners
        .Select(p => new
        {
            p.DeliveryPartnerId,
            Name = p.FirstName + " " + p.LastName,
            p.ContactNumber,
            p.AvailabilityStatus,
            p.DeliveryPartnerRating,
            p.City,

    DistanceInKm = Math.Round(
    CalculateDistance(latitude,longitude, p.Latitude, p.Longitude),2)
})
        .Where(p => p.DistanceInKm <= partnerRadius)
        .OrderBy(p => p.DistanceInKm)
        .ToList();

    return Ok(new
    {
        Success = true,
        Radius = partnerRadius,
        TotalPartners = result.Count,
        DeliveryPartners = result
    });
}



 //Get Available Partners for an order
[HttpGet("orders/{orderId}/available-partners")]
public async Task<IActionResult> GetAvailablePartners(int orderId)
{
    

    var order = await _context.Orders
        .FirstOrDefaultAsync(o => o.OrderId == orderId);

    if (order == null)
        return NotFound(new
        {
            Success = false,
            Message = "Order not found."
        });

    var restaurant = await _context.Restaurants
        .FirstOrDefaultAsync(r => r.RestaurantId == order.RestaurantId);

    if (restaurant == null)
        return NotFound(new
        {
            Success = false,
            Message = "Restaurant not found."
        });
    var platformSettings = await _context.PlatformSettings.FirstOrDefaultAsync();

if (platformSettings == null)
{
    return StatusCode(500, new
    {
        Success = false,
        Message = "Platform settings not found."
    });
}

double partnerRadius = Convert.ToDouble(platformSettings.PartnerAssignmentRadius);
    var partners = await _context.DeliveryPartners
        .Where(p =>
            p.ApprovalStatus == "Approved" &&
            p.AvailabilityStatus == "Available")
        .ToListAsync();
var result = partners
    .Select(p => new
    {
        p.DeliveryPartnerId,
        Name = p.FirstName + " " + p.LastName,
        p.ContactNumber,

        Distance = Math.Round(
            CalculateDistance(
                restaurant.Latitude,
                restaurant.Longitude,
                p.Latitude,
                p.Longitude), 2)
    })
    .Where(p => p.Distance <= partnerRadius)
    .OrderBy(p => p.Distance)
    .ToList();

    return Ok(new
    {
        Success = true,
        DeliveryPartners = result
    });
}


// Assign Delivery Partner
[HttpPut("orders/{orderId}/assign-partner/{partnerId}")]
public async Task<IActionResult> AssignPartner(int orderId, int partnerId)
{
    var order = await _context.Orders
        .FirstOrDefaultAsync(o => o.OrderId == orderId);

    if (order == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Order not found."
        });
    }

    var restaurant = await _context.Restaurants
        .FirstOrDefaultAsync(r => r.RestaurantId == order.RestaurantId);

    if (restaurant == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Restaurant not found."
        });
    }

    var partner = await _context.DeliveryPartners
        .FirstOrDefaultAsync(p => p.DeliveryPartnerId == partnerId);

    if (partner == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Delivery partner not found."
        });
    }

    if (partner.ApprovalStatus != "Approved" ||
        partner.AvailabilityStatus != "Available")
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Partner is not available."
        });
    }

    var platformSettings = await _context.PlatformSettings.FirstOrDefaultAsync();

    if (platformSettings == null)
    {
        return StatusCode(500, new
        {
            Success = false,
            Message = "Platform settings not found."
        });
    }

    double partnerRadius = Convert.ToDouble(platformSettings.PartnerAssignmentRadius);

    double distance = CalculateDistance(
        restaurant.Latitude,
        restaurant.Longitude,
        partner.Latitude,
        partner.Longitude);

    if (distance > partnerRadius)
    {
        return BadRequest(new
        {
            Success = false,
            Message = $"Selected partner is outside the configured {partnerRadius} km assignment radius."
        });
    }

    var existingAssignment = await _context.DeliveryAssignments
        .FirstOrDefaultAsync(a =>
            a.OrderId == orderId &&
            (a.AssignmentStatus == "Assigned" ||
            a.AssignmentStatus == "Accepted"));

    if (existingAssignment != null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Order is already assigned."
        });
    }

    DeliveryAssignment assignment = new DeliveryAssignment
    {
        OrderId = orderId,
        DeliveryPartnerId = partnerId,
        AssignmentStatus = "Assigned",
        AssignedAt = DateTime.Now
    };

    _context.DeliveryAssignments.Add(assignment);

    await _context.SaveChangesAsync();

    return Ok(new
    {
        Success = true,
        Message = "Delivery partner assigned successfully."
    });
}

[HttpPut("platform-settings")]
public async Task<IActionResult> UpdatePlatformSettings(UpdatePlatformSettingsRequest request)
{
    var platformSettings = await _context.PlatformSettings.FirstOrDefaultAsync();

    if (platformSettings == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Platform settings not found."
        });
    }
    if (request.BaseDeliveryFee < 0 ||
    request.DeliveryFeePerKm < 0 ||
    request.MinimumDeliveryFee < 0 ||
    request.MaximumDeliveryFee < 0)
{
    return BadRequest(new
    {
        Success = false,
        Message = "Delivery fee values cannot be negative."
    });
}

if (request.MinimumDeliveryFee > request.MaximumDeliveryFee)
{
    return BadRequest(new
    {
        Success = false,
        Message = "Minimum delivery fee cannot exceed maximum delivery fee."
    });
}
if (request.PlatformFeePercentage < 0 ||
    request.PlatformFeePercentage > 100)
{
    return BadRequest(new
    {
        Success = false,
        Message = "Platform fee percentage must be between 0 and 100."
    });
}
    platformSettings.RestaurantSearchRadius = request.RestaurantSearchRadius;
    platformSettings.PartnerAssignmentRadius = request.PartnerAssignmentRadius;
    platformSettings.PlatformCommissionPercentage = request.PlatformCommissionPercentage;
    platformSettings.AverageDeliverySpeed = request.AverageDeliverySpeed;
    platformSettings.BaseDeliveryFee = request.BaseDeliveryFee;
    platformSettings.DeliveryFeePerKm = request.DeliveryFeePerKm;
    platformSettings.MinimumDeliveryFee = request.MinimumDeliveryFee;
    platformSettings.MaximumDeliveryFee = request.MaximumDeliveryFee;
    platformSettings.PlatformFeePercentage =request.PlatformFeePercentage;

    platformSettings.UpdatedAt = DateTime.Now;

    await _context.SaveChangesAsync();

    return Ok(new
    {
        Success = true,
        Message = "Platform settings updated successfully."
    });
}


[HttpGet("platform-settings")]
public async Task<IActionResult> GetPlatformSettings()
{
    var platformSettings = await _context.PlatformSettings.FirstOrDefaultAsync();

    if (platformSettings == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Platform settings not found."
        });
    }

    return Ok(new
    {
        Success = true,
        PlatformSettings = platformSettings
    });
}

// Suspend User
[HttpPut("users/{userId}/suspend")]
public async Task<IActionResult> SuspendUser(int userId)
{
    var user = await _context.Users
        .FirstOrDefaultAsync(u => u.UserId == userId);

    if (user == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "User not found."
        });
    }

    if (!user.IsActive)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "User is already suspended."
        });
    }

    user.IsActive = false;
    if (user.Role == "RestaurantOwner")
{
    var owner = await _context.RestaurantOwners
        .FirstOrDefaultAsync(o => o.UserId == user.UserId);

    if (owner != null)
    {
        var restaurant = await _context.Restaurants
            .FirstOrDefaultAsync(r => r.RestaurantOwnerId == owner.RestaurantOwnerId);

        if (restaurant != null)
        {
            restaurant.IsActive = false;
        }
    }
}

await _context.SaveChangesAsync();

var adminUserId = int.Parse(User.FindFirst("UserId")!.Value);

await _auditLogService.LogAsync(
    adminUserId,
    "Suspend",
    "User",
    user.UserId,
    $"{user.Role} account '{user.Email}' was suspended by admin."
);

return Ok(new
{
    Success = true,
    Message = $"{user.Role} account has been suspended successfully."
});
}

// Activate User
[HttpPut("users/{userId}/activate")]
public async Task<IActionResult> ActivateUser(int userId)
{
    var user = await _context.Users
        .FirstOrDefaultAsync(u => u.UserId == userId);

    if (user == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "User not found."
        });
    }

    if (user.IsActive)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "User is already active."
        });
    }

    user.IsActive = true;
    if (user.Role == "RestaurantOwner")
{
    var owner = await _context.RestaurantOwners
        .FirstOrDefaultAsync(o => o.UserId == user.UserId);

    if (owner != null)
    {
        var restaurant = await _context.Restaurants
            .FirstOrDefaultAsync(r => r.RestaurantOwnerId == owner.RestaurantOwnerId);

        if (restaurant != null)
        {
            restaurant.IsActive = true;
        }
    }
}
   await _context.SaveChangesAsync();

var adminUserId = int.Parse(User.FindFirst("UserId")!.Value);

await _auditLogService.LogAsync(
    adminUserId,
    "Activate",
    "User",
    user.UserId,
   $"{user.Role} account '{user.Email}' was activated by admin."
);

    return Ok(new
    {
        Success = true,
        Message = $"{user.Role} account has been activated successfully."
    });
}

//Suspend Restaurant
[HttpPut("restaurants/{restaurantId}/suspend")]
[Authorize(Roles = "Admin")]
public async Task<IActionResult> SuspendRestaurant(int restaurantId)
{
    var restaurant = await _context.Restaurants
        .FirstOrDefaultAsync(r => r.RestaurantId == restaurantId);

    if (restaurant == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Restaurant not found."
        });
    }

    if (!restaurant.IsActive)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Restaurant is already suspended."
        });
    }

    restaurant.IsActive = false;

    var adminUserId = int.Parse(User.FindFirst("UserId")!.Value);

await _auditLogService.LogAsync(
    adminUserId,
    "Suspend",
    "Restaurant",
    restaurant.RestaurantId,
    $"Restaurant '{restaurant.RestaurantName}' was suspended by admin."
);

    return Ok(new
    {
        Success = true,
        Message = "Restaurant suspended successfully."
    });
}



//Activate Restaurant
[HttpPut("restaurants/{restaurantId}/activate")]
public async Task<IActionResult> ActivateRestaurant(int restaurantId)
{
    var restaurant = await _context.Restaurants
        .FirstOrDefaultAsync(r => r.RestaurantId == restaurantId);

    if (restaurant == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Restaurant not found."
        });
    }

    if (restaurant.IsActive)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Restaurant is already active."
        });
    }

    restaurant.IsActive = true;

    await _context.SaveChangesAsync();
    var adminUserId = int.Parse(User.FindFirst("UserId")!.Value);

await _auditLogService.LogAsync(
    adminUserId,
    "Activate",
    "Restaurant",
    restaurant.RestaurantId,
    $"Restaurant '{restaurant.RestaurantName}' was activated by admin."
);

    return Ok(new
    {
        Success = true,
        Message = "Restaurant activated successfully."
    });

}

//Issues
[HttpGet("issues")]
public async Task<IActionResult> GetIssues(
    int? issueId,
    int? orderId,
    int? reportedByUserId,
    SupportIssueStatus? status,
    SupportIssuePriority? priority,
    IssueType? issueType)
{
    var query = _context.SupportIssues.AsQueryable();

    if (issueId.HasValue)
    {
        query = query.Where(s =>
            s.SupportIssueId == issueId.Value);
    }

    if (orderId.HasValue)
    {
        query = query.Where(s =>
            s.OrderId == orderId.Value);
    }

    if (reportedByUserId.HasValue)
    {
        query = query.Where(s =>
            s.ReportedByUserId == reportedByUserId.Value);
    }

    if (status.HasValue)
    {
        query = query.Where(s =>
            s.Status == status.Value);
    }

    if (priority.HasValue)
    {
        query = query.Where(s =>
            s.Priority == priority.Value);
    }

    if (issueType.HasValue)
    {
        query = query.Where(s =>
            s.IssueType == issueType.Value);
    }

    var issues = await query
        .OrderByDescending(s => s.CreatedAt)
        .ToListAsync();

    var result = new List<object>();

    foreach (var issue in issues)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u =>
                u.UserId == issue.ReportedByUserId);

        result.Add(new
        {
            issue.SupportIssueId,
            issue.OrderId,
            issue.ReportedByUserId,

            ReporterEmail = user?.Email,
            ReporterRole = user?.Role.ToString(),

            IssueType = issue.IssueType.ToString(),
            issue.Description,

            Status = issue.Status.ToString(),
            Priority = issue.Priority.ToString(),

            ResolutionType = issue.ResolutionType?.ToString(),
            issue.Resolution,

            issue.CreatedAt,
            issue.ResolvedByAdminId,
            issue.ResolvedAt
        });
    }

    return Ok(new
    {
        Success = true,
        TotalIssues = result.Count,
        Issues = result
    });
}

//Complete info of an issue
[HttpGet("issues/{issueId}")]
public async Task<IActionResult> GetIssue(int issueId)
{
    var issue = await _context.SupportIssues
        .FirstOrDefaultAsync(s =>
            s.SupportIssueId == issueId);

    if (issue == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Support issue not found."
        });
    }

    var user = await _context.Users
        .FirstOrDefaultAsync(u =>
            u.UserId == issue.ReportedByUserId);

    return Ok(new
    {
        Success = true,

        Issue = new
        {
            issue.SupportIssueId,
            issue.OrderId,
            issue.ReportedByUserId,

            ReporterEmail = user?.Email,
            ReporterRole = user?.Role.ToString(),

            IssueType = issue.IssueType.ToString(),
            issue.Description,

            Status = issue.Status.ToString(),
            Priority = issue.Priority.ToString(),

            ResolutionType =
                issue.ResolutionType?.ToString(),

            issue.Resolution,
            issue.CreatedAt,
            issue.ResolvedByAdminId,
            issue.ResolvedAt
        }
    });
}


// CANCEL ORDER 
[HttpPut("orders/{id}/cancel")]
public async Task<IActionResult> CancelOrderByAdmin(
    int id,
    AdminCancelOrderRequest request)
{
    var order = await _context.Orders
        .FirstOrDefaultAsync(o => o.OrderId == id);

    if (order == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Order not found."
        });
    }

    if (order.OrderStatus == "Cancelled")
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Order is already cancelled."
        });
    }

    if (order.OrderStatus == "Delivered")
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Delivered orders cannot be cancelled."
        });
    }

    if (order.OrderStatus == "PickedUp" ||
        order.OrderStatus == "OutForDelivery")
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Order cannot be cancelled after pickup."
        });
    }

    if (string.IsNullOrWhiteSpace(request.CancellationReason))
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Cancellation reason is required."
        });
    }

    var activeAssignment = await _context.DeliveryAssignments
        .FirstOrDefaultAsync(a =>
            a.OrderId == order.OrderId &&
            (a.AssignmentStatus == "Assigned" ||
             a.AssignmentStatus == "Accepted"));

    if (activeAssignment != null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Order currently has an active delivery assignment."
        });
    }

    order.OrderStatus = "Cancelled";
    order.CancelledBy = "Admin";
    order.CancellationReason =
        request.CancellationReason.Trim();
    order.DeliveryPartnerId = null;

    await _context.SaveChangesAsync();

    return Ok(new
    {
        Success = true,
        Message = "Order cancelled successfully.",
        OrderId = order.OrderId,
        CancelledBy = order.CancelledBy,
        CancellationReason = order.CancellationReason
    });
}


//Priority
[HttpPut("issues/{issueId}/priority")]
public async Task<IActionResult> UpdateIssuePriority(
    int issueId,
    UpdateIssuePriorityRequest request)
{
    var issue = await _context.SupportIssues
        .FirstOrDefaultAsync(s =>
            s.SupportIssueId == issueId);

    if (issue == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Support issue not found."
        });
    }

    if (issue.Status == SupportIssueStatus.Resolved ||
        issue.Status == SupportIssueStatus.Rejected)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Cannot change priority of a closed issue."
        });
    }

    issue.Priority = request.Priority;

    await _context.SaveChangesAsync();

    return Ok(new
    {
        Success = true,
        Message = "Issue priority updated successfully.",
        SupportIssueId = issue.SupportIssueId,
        Priority = issue.Priority.ToString()
    });
}

//Issue Status
[HttpPut("issues/{issueId}/status")]
public async Task<IActionResult> UpdateIssueStatus(
    int issueId,
    UpdateIssueStatusRequest request)
{
    var issue = await _context.SupportIssues
        .FirstOrDefaultAsync(s =>
            s.SupportIssueId == issueId);

    if (issue == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Support issue not found."
        });
    }

    if (issue.Status == SupportIssueStatus.Resolved ||
        issue.Status == SupportIssueStatus.Rejected)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "This issue is already closed."
        });
    }

    if (request.Status == SupportIssueStatus.Resolved)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Use the resolve API to resolve the issue."
        });
    }

    issue.Status = request.Status;

    await _context.SaveChangesAsync();

    return Ok(new
    {
        Success = true,
        Message = "Issue status updated successfully.",
        SupportIssueId = issue.SupportIssueId,
        Status = issue.Status.ToString()
    });
}

//Resolve an issue
[HttpPut("issues/{issueId}/resolve")]
public async Task<IActionResult> ResolveIssue(
    int issueId,
    ResolveSupportIssueRequest request)
{
    var issue = await _context.SupportIssues
        .FirstOrDefaultAsync(s =>
            s.SupportIssueId == issueId);

    if (issue == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Support issue not found."
        });
    }

    if (issue.Status == SupportIssueStatus.Resolved)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Issue is already resolved."
        });
    }

    if (issue.Status == SupportIssueStatus.Rejected)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Rejected issue cannot be resolved."
        });
    }

    if (string.IsNullOrWhiteSpace(request.Resolution))
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Resolution details are required."
        });
    }

    var adminUserId = int.Parse(
        User.FindFirst("UserId")!.Value);

    issue.Status = SupportIssueStatus.Resolved;

    issue.ResolutionType = request.ResolutionType;

    issue.Resolution = request.Resolution.Trim();

    issue.ResolvedByAdminId = adminUserId;

    issue.ResolvedAt = DateTime.Now;

    await _context.SaveChangesAsync();
   

await _auditLogService.LogAsync(
    adminUserId,
    "Resolve",
    "DeliveryIssue",
    issue.SupportIssueId,
    $"Delivery issue resolved by admin. Resolution: {request.Resolution}"
);

    return Ok(new
    {
        Success = true,
        Message = "Issue resolved successfully.",

        SupportIssueId = issue.SupportIssueId,

        Status = issue.Status.ToString(),

        ResolutionType =
            issue.ResolutionType.ToString(),

        issue.Resolution,

        issue.ResolvedByAdminId,
        issue.ResolvedAt
    });
}
[HttpGet("audit-logs")]
public async Task<IActionResult> GetAuditLogs(
    string? entityType,
    string? action,
    int? userId)
{
    var query = _context.AuditLogs.AsQueryable();

    if (!string.IsNullOrEmpty(entityType))
        query = query.Where(a => a.EntityType == entityType);

    if (!string.IsNullOrEmpty(action))
        query = query.Where(a => a.Action == action);

    if (userId.HasValue)
        query = query.Where(a => a.UserId == userId.Value);

    var logs = await query
        .OrderByDescending(a => a.CreatedAt)
        .ToListAsync();

    return Ok(new
    {
        Success = true,
        AuditLogs = logs
    });
}
[HttpPost("test-email")]
public async Task<IActionResult> TestEmail()
{
    await _emailService.SendEmailAsync(
        "youremail@gmail.com",
        "SMTP Test",
        @"<h2>Hello</h2>
        <p>SAMPLE.</p>
        ");

    return Ok(new
    {
        Success = true,
        Message = "Email sent successfully."
    });
}

    // Distance Calculation
private double CalculateDistance(decimal lat1, decimal lon1, decimal lat2, decimal lon2)
{
    const double earthRadius = 6371;

    double dLat = (double)(lat2 - lat1) * Math.PI / 180;
    double dLon = (double)(lon2 - lon1) * Math.PI / 180;

    double a =
        Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
        Math.Cos((double)lat1 * Math.PI / 180) *
        Math.Cos((double)lat2 * Math.PI / 180) *
        Math.Sin(dLon / 2) *
        Math.Sin(dLon / 2);

    double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

    return earthRadius * c;
}
    
    
    
    
    
    }
}