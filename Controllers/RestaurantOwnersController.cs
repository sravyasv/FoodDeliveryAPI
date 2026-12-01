using FoodDeliveryAPI.Data;
using FoodDeliveryAPI.DTOs;
using FoodDeliveryAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using FoodDeliveryAPI.Services;
using FoodDeliveryAPI.Services.Interfaces;
using FoodDeliveryAPI.Utilities;
using FoodDeliveryAPI.Enums;
namespace FoodDeliveryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "RestaurantOwner")]
    public class RestaurantOwnersController : ControllerBase
    {
        private readonly FoodDeliveryDbContext _context;
        private readonly NotificationService _notificationService;
        private readonly IEmailService _emailService;
        private readonly IDeliveryAssignmentService _deliveryAssignmentService;
        
        public RestaurantOwnersController(FoodDeliveryDbContext context,NotificationService notificationService,IEmailService emailService,IDeliveryAssignmentService deliveryAssignmentService)
    {
        _context = context;
        _notificationService = notificationService;
        _emailService = emailService;
        _deliveryAssignmentService = deliveryAssignmentService;
    }

     // REGISTER
[AllowAnonymous]
[HttpPost("register")]
public async Task<IActionResult> Register(RestaurantOwnerRegisterRequest request)
{
    using var transaction = await _context.Database.BeginTransactionAsync();

    try
    {
        if (_context.Users.Any(u => u.Email == request.Email))
        {
            return BadRequest("Email already exists.");
        }

        User user = new User
        {
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = "RestaurantOwner",
            IsActive = true,
            CreatedAt = DateTime.Now
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        RestaurantOwner owner = new RestaurantOwner
        {
            UserId = user.UserId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            ContactNumber = request.ContactNumber
        };

        _context.RestaurantOwners.Add(owner);
        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        return Ok(new
        {
            Success = true,
            Message = "Restaurant Owner registered successfully."
        });
    }
    catch (Exception ex)
    {
        await transaction.RollbackAsync();

        return StatusCode(500, new
        {
            Success = false,
            Message = ex.Message
        });
    }
}

 //GET ACTIVE ORDERS

[HttpGet("orders")]
public async Task<IActionResult> GetOrders()
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);
    var owner = await _context.RestaurantOwners.FirstOrDefaultAsync(r => r.UserId == userId);
    var restaurant = await _context.Restaurants.FirstOrDefaultAsync(r => r.RestaurantOwnerId == owner!.RestaurantOwnerId);

    if (restaurant == null) return BadRequest(new { Success = false, Message = "Restaurant not found." });

    var activeStatuses = new List<string> { 
        "Preparing", 
        "ReadyForPickup", 
        "Assigned", 
        "PickedUp", 
        "OutForDelivery" 
    };

    var activeOrders = await _context.Orders
        .Where(o => 
            o.RestaurantId == restaurant.RestaurantId && 
            (o.RestaurantResponse == "Pending" || activeStatuses.Contains(o.OrderStatus)))
        .OrderByDescending(o => o.OrderDate)
        .Select(o => new
        {
            o.OrderId,
            o.OrderDate,
            o.CustomerId,
            o.TotalAmount,
            o.PaymentMethod,
            o.PaymentStatus,
            o.RestaurantResponse,
            o.OrderStatus,
            o.DeliveryAddress,
            o.DeliveryPartnerId 
        })
        .ToListAsync();

    return Ok(activeOrders);
}


//Accept Order
[HttpPut("accepting-orders")]

public async Task<IActionResult> UpdateAcceptingOrders(bool isAcceptingOrders)
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var owner = await _context.RestaurantOwners
        .FirstOrDefaultAsync(o => o.UserId == userId);

    if (owner == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Restaurant owner not found."
        });
    }

    var restaurant = await _context.Restaurants
        .FirstOrDefaultAsync(r => r.RestaurantOwnerId == owner.RestaurantOwnerId);

    if (restaurant == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Restaurant not found."
        });
    }

    restaurant.IsAcceptingOrders = isAcceptingOrders;

    await _context.SaveChangesAsync();

    return Ok(new
    {
        Success = true,
        Message = isAcceptingOrders
            ? "Restaurant is now accepting orders."
            : "Restaurant is temporarily not accepting orders."
    });
}


// ORDER HISTORY

[HttpGet("orders/history")]
public async Task<IActionResult> GetOrderHistory()
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var owner = await _context.RestaurantOwners
        .FirstOrDefaultAsync(r => r.UserId == userId);

    var restaurant = await _context.Restaurants
        .FirstOrDefaultAsync(r => r.RestaurantOwnerId == owner!.RestaurantOwnerId);

    if (restaurant == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Restaurant not found."
        });
    }

    var historyOrders = await _context.Orders
        .Where(o =>
            o.RestaurantId == restaurant.RestaurantId &&
            (o.OrderStatus == "Delivered" ||
             o.OrderStatus == "Cancelled"))
        .OrderByDescending(o => o.OrderDate)
        .Select(o => new
        {
            o.OrderId,
            o.OrderDate,
            o.CustomerId,
            o.TotalAmount,
            o.PaymentMethod,
            o.PaymentStatus,
            o.OrderStatus,
            o.DeliveryAddress,

            CancelledBy =
                o.RestaurantResponse == "Rejected"
                    ? "Restaurant"
                    : o.OrderStatus == "Cancelled"
                        ? "Customer"
                        : null,

            o.CancellationReason
        })
        .ToListAsync();

    return Ok(new
    {
        Success = true,
        OrderHistory = historyOrders
    });
}


//ACCEPT ORDER
// ACCEPT ORDER
[HttpPut("orders/{id}/accept")]
public async Task<IActionResult> AcceptOrder(int id)
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var owner = await _context.RestaurantOwners
        .FirstOrDefaultAsync(r => r.UserId == userId);

    if (owner == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Restaurant owner not found."
        });
    }

    var restaurant = await _context.Restaurants
        .FirstOrDefaultAsync(r =>
            r.RestaurantOwnerId == owner.RestaurantOwnerId);

    if (restaurant == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Restaurant not found."
        });
    }

    var settings = await _context.PlatformSettings
        .FirstOrDefaultAsync();

    if (settings == null)
    {
        return StatusCode(500, new
        {
            Success = false,
            Message = "Platform settings not found."
        });
    }

    var order = await _context.Orders
        .FirstOrDefaultAsync(o =>
            o.OrderId == id &&
            o.RestaurantId == restaurant.RestaurantId);

    if (order == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Order not found."
        });
    }

    if (order.RestaurantResponse != "Pending")
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Order has already been processed."
        });
    }

    if (order.RestaurantResponseDeadline.HasValue &&
        DateTime.Now > order.RestaurantResponseDeadline.Value)
    {
        order.RestaurantResponse = "Expired";

        await _context.SaveChangesAsync();

        return BadRequest(new
        {
            Success = false,
            Message = "Restaurant response time has expired."
        });
    }

    order.RestaurantResponse = "Accepted";
    order.OrderStatus = "Preparing";

    var customer = await _context.Customers
        .FirstOrDefaultAsync(c => c.CustomerId == order.CustomerId);

    if (customer == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Customer not found."
        });
    }

    var customerUser = await _context.Users
        .FirstOrDefaultAsync(u => u.UserId == customer.UserId);

    if (customerUser == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Customer user account not found."
        });
    }

    var orderItems = await _context.OrderItems
        .Where(oi => oi.OrderId == order.OrderId)
        .Join(
            _context.MenuItems,
            oi => oi.MenuItemId,
            mi => mi.MenuItemId,
            (oi, mi) => new
            {
                mi.ItemName,
                oi.Quantity
            })
        .ToListAsync();

    string menuItemsHtml = string.Join(
        "",
        orderItems.Select(i =>
            $"<tr>" +
            $"<td style='padding:5px'>{i.ItemName}</td>" +
            $"<td style='padding:5px;text-align:center'>{i.Quantity}</td>" +
            $"</tr>"));

    string customerEmailBody = string.Empty;
    string deliveryPartnerEmailBody = string.Empty;

    // Find the nearest eligible delivery partner
    var nearestPartner =
        await _deliveryAssignmentService
            .FindNextAvailablePartnerAsync(
                order.OrderId,
                restaurant,0);

    if (nearestPartner != null)
    {
        order.DeliveryPartnerId =
            nearestPartner.DeliveryPartnerId;

        var assignment = new DeliveryAssignment
        {
            OrderId = order.OrderId,
            DeliveryPartnerId = nearestPartner.DeliveryPartnerId,
            AssignmentStatus = "Assigned",
            AssignedAt = DateTime.Now,
            ResponseDeadline = DateTime.Now.AddMinutes(
                settings.DeliveryPartnerResponseTimeoutMinutes)
        };

        _context.DeliveryAssignments.Add(assignment);

        customerEmailBody =
            EmailTemplateBuilder.BuildOrderAcceptedNotification(
                customerName: customer.FirstName,
                orderId: order.OrderId,
                restaurantName: restaurant.RestaurantName,
                menuItemsHtml: menuItemsHtml,
                totalAmount: order.TotalAmount);

        deliveryPartnerEmailBody =
            EmailTemplateBuilder.BuildDeliveryPartnerAssignedNotification(
                partnerName :
                    nearestPartner.FirstName + " " +
                    nearestPartner.LastName,
                orderId: order.OrderId,
                restaurantName: restaurant.RestaurantName,
                pickupLocation: restaurant.Location,
                customerName :
                    customer.FirstName + " " +
                    customer.LastName,
                customerEmail: customerUser.Email,
                menuItemsHtml: menuItemsHtml,
                deliveryAddress: order.DeliveryAddress);

        _notificationService.SendNotification(
            nearestPartner.FirstName + " " +
            nearestPartner.LastName,
            $"You have a new delivery request.\n" +
            $"Order ID : {order.OrderId}\n" +
            $"Restaurant : {restaurant.RestaurantName}\n" +
            $"Please accept or reject the request.");
    }
await _context.SaveChangesAsync();

try
{
    // Notify customer that restaurant accepted the order
    await _emailService.SendEmailAsync(
        customerUser.Email,
        $"Order Accepted - Order #{order.OrderId}",
        EmailTemplateBuilder.BuildOrderAcceptedNotification(
            customerName: customer.FirstName,
            orderId: order.OrderId,
            restaurantName: restaurant.RestaurantName,
            menuItemsHtml: menuItemsHtml,
            totalAmount: order.TotalAmount));

    // Notify delivery partner only when one was assigned
    if (nearestPartner != null)
    {
        var partnerUser = await _context.Users
            .FirstOrDefaultAsync(u =>
                u.UserId == nearestPartner.UserId);

        if (partnerUser != null)
        {
            await _emailService.SendEmailAsync(
                partnerUser.Email,
                $"New Delivery Assignment - Order #{order.OrderId}",
                deliveryPartnerEmailBody);
        }
    }
}
catch (Exception)
{
   
}

    return Ok(new
    {
        Success = true,
        Message = nearestPartner != null
            ? "Order accepted. A delivery request has been sent to the nearest available delivery partner."
            : "Order accepted. No eligible delivery partner is currently available."
    });
}


            


// MARK ORDER AS READY

[HttpPut("orders/{id}/ready")]
public async Task<IActionResult> MarkOrderReady(int id)
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var owner = await _context.RestaurantOwners
        .FirstOrDefaultAsync(r => r.UserId == userId);

    var restaurant = await _context.Restaurants
        .FirstOrDefaultAsync(r => r.RestaurantOwnerId == owner!.RestaurantOwnerId);

    var order = await _context.Orders
        .FirstOrDefaultAsync(o =>
            o.OrderId == id &&
            o.RestaurantId == restaurant!.RestaurantId);

    if (order == null)
        return NotFound(new
        {
            Success = false,
            Message = "Order not found."
        });

    if (order.OrderStatus != "Preparing"&& order.OrderStatus != "Assigned")
        return BadRequest(new
        {
            Success = false,
            Message = "Cannot be marked as ready."
        });

    order.OrderStatus = "ReadyForPickup";

    var customer = await _context.Customers
        .FirstOrDefaultAsync(c => c.CustomerId == order.CustomerId);
        if (restaurant == null)
{
    return NotFound(new
    {
        Success = false,
        Message = "Restaurant not found."
    });
}
int remainingMinutes =
    await CalculateTravelMinutes(order, restaurant);

    await _context.SaveChangesAsync();

    if (customer != null)
    {
        _notificationService.SendNotification(
            customer.FirstName + " " + customer.LastName,
            $"Your food is ready!\n\n" +
            $"Order ID : {order.OrderId}\n" +
            $"Estimated Delivery Time : {remainingMinutes} minutes.\n\n" +
            $"Our delivery partner will pick it up shortly.");
    }

    return Ok(new
    {
        Success = true,
        Message = "Food is marked as ready for the driver to pick up."
    });
}


// CalculateDistance 
// Haversine formula 
    private double CalculateDistance(decimal lat1, decimal lon1, decimal lat2, decimal lon2)
{
    var R = 6371; // Earth's radius in kms
    
    //dec to doub
    double dLat1 = (double)lat1;
    double dLon1 = (double)lon1;
    double dLat2 = (double)lat2;
    double dLon2 = (double)lon2;

    // degrees to radians
    var dLat = ToRadians(dLat2 - dLat1);
    var dLon = ToRadians(dLon2 - dLon1);
    
    
    var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
            Math.Cos(ToRadians(dLat1)) * Math.Cos(ToRadians(dLat2)) *
            Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            
    var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    
    //final distance in kilometers
    return R * c; 
}  

// Converts degrees to radians for the math functions
    private double ToRadians(double val)
{
    return (Math.PI / 180) * val;
}  



//REJECT

[HttpPut("orders/{id}/reject")]
        public async Task<IActionResult> RejectOrder(int id)
        {
            var userId = int.Parse(User.FindFirst("UserId")!.Value);
            var owner = await _context.RestaurantOwners.FirstOrDefaultAsync(r => r.UserId == userId);
            var restaurant = await _context.Restaurants.FirstOrDefaultAsync(r => r.RestaurantOwnerId == owner!.RestaurantOwnerId);

            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.OrderId == id && o.RestaurantId == restaurant!.RestaurantId);

            if (order == null) return NotFound(new { Success = false, Message = "Order not found." });
            if (order.RestaurantResponse != "Pending") return BadRequest(new { Success = false, Message = "Order has already been processed." });
            if (order.RestaurantResponseDeadline.HasValue &&
    DateTime.Now > order.RestaurantResponseDeadline.Value)
{
    order.RestaurantResponse = "Expired";

    await _context.SaveChangesAsync();

    return BadRequest(new
    {
        Success = false,
        Message = "Restaurant response time has expired."
    });
}
            order.RestaurantResponse = "Rejected";
            order.OrderStatus = "Cancelled";
            order.CancellationReason = "Rejected by restaurant.";

            await _context.SaveChangesAsync();
            return Ok(new { Success = true, Message = "Order rejected successfully." });
        }

//Report issues
[HttpPost("orders/{orderId}/issues")]
public async Task<IActionResult> ReportRestaurantIssue(
    int orderId,
    ReportSupportIssueRequest request)
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    // Find restaurant owner using logged-in UserId
    var owner = await _context.RestaurantOwners
        .FirstOrDefaultAsync(o => o.UserId == userId);

    if (owner == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Restaurant owner not found."
        });
    }

    // Find restaurant belonging to this owner
    var restaurant = await _context.Restaurants
        .FirstOrDefaultAsync(r =>
            r.RestaurantOwnerId == owner.RestaurantOwnerId);

    if (restaurant == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Restaurant not found."
        });
    }

    // Issue types allowed for restaurant owners
    var allowedTypes = new[]
    {
        IssueType.OrderCancellation,
        IssueType.SettlementIssue,
        IssueType.DeliveryPartnerIssue,
        IssueType.CustomerIssue,
        IssueType.MenuIssue,
        IssueType.Other
    };

    if (!allowedTypes.Contains(request.IssueType))
    {
        return BadRequest(new
        {
            Success = false,
            Message = "This issue type is not available for restaurant owners."
        });
    }

    if (string.IsNullOrWhiteSpace(request.Description))
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Issue description is required."
        });
    }

    // Make sure the order belongs to this restaurant
    var order = await _context.Orders
        .FirstOrDefaultAsync(o =>
            o.OrderId == orderId &&
            o.RestaurantId == restaurant.RestaurantId);

    if (order == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Order not found for this restaurant."
        });
    }

    // Prevent multiple open issues for the same order
    var existingIssue = await _context.SupportIssues
        .FirstOrDefaultAsync(s =>
            s.OrderId == orderId &&
            s.ReportedByUserId == userId &&
            s.Status != SupportIssueStatus.Resolved &&
            s.Status != SupportIssueStatus.Rejected);

    if (existingIssue != null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "You already have an open issue for this order."
        });
    }

    // Create support issue
    var issue = new SupportIssue
    {
        OrderId = orderId,
        ReportedByUserId = userId,
        IssueType = request.IssueType,
        Description = request.Description.Trim(),

        // Admin/support manages these later
        Status = SupportIssueStatus.Open,
        Priority = SupportIssuePriority.Medium,

        CreatedAt = DateTime.Now
    };

    _context.SupportIssues.Add(issue);

    await _context.SaveChangesAsync();

    return Ok(new
    {
        Success = true,
        Message = "Issue reported successfully.",
        SupportIssueId = issue.SupportIssueId,
        OrderId = orderId,
        IssueType = issue.IssueType.ToString(),
        Status = issue.Status.ToString()
    });
}

//FEEDBACK
[HttpGet("feedback")]
public async Task<IActionResult> GetRestaurantFeedback()
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var owner = await _context.RestaurantOwners
        .FirstOrDefaultAsync(o => o.UserId == userId);

    if (owner == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Restaurant owner not found."
        });
    }

    var restaurant = await _context.Restaurants
        .FirstOrDefaultAsync(r => r.RestaurantOwnerId == owner.RestaurantOwnerId);

    if (restaurant == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Restaurant not found."
        });
    }

    var feedbacks = await _context.Feedbacks
        .Where(f => f.RestaurantId == restaurant.RestaurantId)
        .Join(_context.Customers,
            f => f.CustomerId,
            c => c.CustomerId,
            (f, c) => new
            {
                CustomerName = c.FirstName + " " + c.LastName,
                f.RestaurantRating,
                Rating = new string('⭐', f.RestaurantRating),
                f.Review,
                f.CreatedAt
            })
        .OrderByDescending(f => f.CreatedAt)
        .ToListAsync();

    return Ok(new
    {
        Success = true,
        Restaurant = restaurant.RestaurantName,
        AverageRating = restaurant.RestaurantRating,
        TotalRatings = restaurant.TotalRatings,
        Feedback = feedbacks
    });
}


// RESTAURANT DASHBOARD
[HttpGet("dashboard")]
public async Task<IActionResult> GetDashboard()
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var owner = await _context.RestaurantOwners
        .FirstOrDefaultAsync(r => r.UserId == userId);

    if (owner == null)
        return BadRequest(new
        {
            Success = false,
            Message = "Restaurant owner not found."
        });

    var restaurant = await _context.Restaurants
        .FirstOrDefaultAsync(r => r.RestaurantOwnerId == owner.RestaurantOwnerId);

    if (restaurant == null)
        return BadRequest(new
        {
            Success = false,
            Message = "Restaurant not found."
        });

    var allOrders = await _context.Orders
        .Where(o => o.RestaurantId == restaurant.RestaurantId)
        .ToListAsync();

    var deliveredOrders = allOrders
        .Where(o => o.OrderStatus == "Delivered")
        .ToList();

    var today = DateTime.Today;

    var todayOrders = allOrders
        .Where(o => o.OrderDate.Date == today)
        .ToList();

    var todayDeliveredOrders = deliveredOrders
        .Where(o => o.OrderDate.Date == today)
        .ToList();

    // Today's Summary
    int todayOrderCount = todayOrders.Count;

    decimal todayGrossSales =
        todayDeliveredOrders.Sum(o => o.TotalAmount);

    decimal todayRestaurantEarnings =
        todayDeliveredOrders.Sum(o => o.RestaurantEarnings);

    // Overall Summary
    int totalOrders = allOrders.Count;

    decimal totalGrossSales =
        deliveredOrders.Sum(o => o.TotalAmount);

    decimal totalRestaurantEarnings =
        deliveredOrders.Sum(o => o.RestaurantEarnings);

    // Current Orders
    int pendingOrders =
        allOrders.Count(o => o.OrderStatus == "Placed");

    int preparingOrders =
        allOrders.Count(o => o.OrderStatus == "Preparing");

    int readyForPickup =
        allOrders.Count(o => o.OrderStatus == "ReadyForPickup");

    // Completed / Cancelled
    int completedOrders =
        deliveredOrders.Count;

    int cancelledOrders =
        allOrders.Count(o => o.OrderStatus == "Cancelled");

    // Top Selling Dish (Delivered Orders Only)
    var deliveredOrderIds = deliveredOrders
        .Select(o => o.OrderId)
        .ToList();

    var topSellingDish = await _context.OrderItems
        .Where(oi => deliveredOrderIds.Contains(oi.OrderId))
        .GroupBy(oi => oi.MenuItemId)
        .Select(g => new
        {
            MenuItemId = g.Key,
            Quantity = g.Sum(x => x.Quantity)
        })
        .OrderByDescending(x => x.Quantity)
        .FirstOrDefaultAsync();

    string? topDishName = null;

    if (topSellingDish != null)
    {
        topDishName = await _context.MenuItems
            .Where(m => m.MenuItemId == topSellingDish.MenuItemId)
            .Select(m => m.ItemName)
            .FirstOrDefaultAsync();
    }

    return Ok(new
    {
        Success = true,

        RestaurantName = restaurant.RestaurantName,

        AverageRating = Math.Round((double)restaurant.RestaurantRating, 1),
        TotalRatings = restaurant.TotalRatings,

        TodayOrders = todayOrderCount,
        TodayGrossSales = todayGrossSales,
        TodayRestaurantEarnings = todayRestaurantEarnings,

        TotalOrders = totalOrders,
        TotalGrossSales = totalGrossSales,
        TotalRestaurantEarnings = totalRestaurantEarnings,

        PendingOrders = pendingOrders,
        PreparingOrders = preparingOrders,
        ReadyForPickup = readyForPickup,

        CompletedOrders = completedOrders,
        CancelledOrders = cancelledOrders,

        TopSellingDish = topDishName
    });
}
private async Task<int> CalculateTravelMinutes(
    Order order,
    Restaurant restaurant)
{
    var settings = await _context.PlatformSettings
        .FirstOrDefaultAsync();

    if (settings == null)
        throw new Exception("Platform settings not found.");

    double averageSpeed =
        Convert.ToDouble(settings.AverageDeliverySpeed);

    double distance = CalculateDistance(
        restaurant.Latitude,
        restaurant.Longitude,
        order.Latitude,
        order.Longitude);

    return (int)Math.Ceiling(
        (distance / averageSpeed) * 60);
}
    }
}