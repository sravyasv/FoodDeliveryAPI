using FoodDeliveryAPI.Data;
using FoodDeliveryAPI.DTOs;
using FoodDeliveryAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using FoodDeliveryAPI.Services;
using FoodDeliveryAPI.Services.Interfaces;

using FoodDeliveryAPI.Enums;
namespace FoodDeliveryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "DeliveryPartner")] 
    public class DeliveryPartnersController : ControllerBase
    {
        private readonly FoodDeliveryDbContext _context;
        private readonly NotificationService _notificationService;
        private readonly IDeliveryAssignmentService _deliveryAssignmentService;
       

public DeliveryPartnersController(
    FoodDeliveryDbContext context,
    NotificationService notificationService,
    IDeliveryAssignmentService deliveryAssignmentService)
{
    _context = context;
    _notificationService = notificationService;
    _deliveryAssignmentService = deliveryAssignmentService;
}

[HttpPost("register")]
[AllowAnonymous] 
public async Task<IActionResult> Register(DeliveryPartnerRegisterRequest request)
{
    using var transaction = await _context.Database.BeginTransactionAsync();

    try
    {
        // Check if user already exists
        if (_context.Users.Any(u => u.Email == request.Email))
        {
            return BadRequest("Email already exists.");
        }

        User user = new User
        {
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = "DeliveryPartner",
            IsActive = true,
            CreatedAt = DateTime.Now
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        DeliveryPartner partner = new DeliveryPartner
        {
            UserId = user.UserId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            ContactNumber = request.ContactNumber,
            Area = request.Area,
            City = request.City,
            Pincode = request.Pincode,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            VehicleType = request.VehicleType,
            VehicleNumber = request.VehicleNumber,
            AvailabilityStatus = "Offline",
            ApprovalStatus = "Pending",
            CreatedAt = DateTime.Now,
            DeliveryPartnerRating = 0,
            TotalRatings = 0
        };

        _context.DeliveryPartners.Add(partner);
        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        return Ok(new
        {
            Success = true,
            Message = "Delivery Partner registered successfully."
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
//DASHBOARD

[HttpGet("dashboard")]
public async Task<IActionResult> GetDashboard()
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var deliveryPartner = await _context.DeliveryPartners
        .FirstOrDefaultAsync(d => d.UserId == userId);

    if (deliveryPartner == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Delivery partner not found."
        });
    }

    var today = DateTime.Today;

    var deliveredOrders = await _context.Orders
        .Where(o =>
            o.DeliveryPartnerId == deliveryPartner.DeliveryPartnerId &&
            o.OrderStatus == "Delivered")
        .ToListAsync();

    var feedbacks = await _context.Feedbacks
        .Where(f => f.DeliveryPartnerId == deliveryPartner.DeliveryPartnerId)
        .ToListAsync();

    return Ok(new
    {
        Success = true,

        TodayEarnings = deliveredOrders
            .Where(o => o.OrderDate.Date == today)
            .Sum(o => o.DeliveryPartnerEarnings),

        TotalEarnings = deliveredOrders
            .Sum(o => o.DeliveryPartnerEarnings),

        TodayDeliveries = deliveredOrders
            .Count(o => o.OrderDate.Date == today),

        TotalDeliveries = deliveredOrders.Count,

        AverageRating = feedbacks.Any()
            ? Math.Round(feedbacks.Average(f => f.DeliveryRating), 1)
            : 0,

        TotalRatings = feedbacks.Count,

        AvailabilityStatus = deliveryPartner.AvailabilityStatus
    });
}
        
[HttpGet("requests")]
public async Task<IActionResult> GetDeliveryRequests()
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var partner = await _context.DeliveryPartners
        .FirstOrDefaultAsync(p => p.UserId == userId);

    if (partner == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Delivery partner profile not found."
        });
    }

    var requests = await _context.DeliveryAssignments
        .Where(a =>
            a.DeliveryPartnerId == partner.DeliveryPartnerId &&
            a.AssignmentStatus == "Assigned")
        .Join(_context.Orders,
            a => a.OrderId,
            o => o.OrderId,
            (a, o) => new
            {
                a.AssignmentId,
                o.OrderId,
                o.OrderDate,
                o.TotalAmount,
                o.PaymentMethod,
                o.PaymentStatus,
                o.OrderStatus,
                o.DeliveryAddress
            })
        .ToListAsync();

    return Ok(requests);
}
        
    //VIEW ASSIGNED ORDERS
    
        [HttpGet("orders")]
        public async Task<IActionResult> GetAssignedOrders()
        {
            var userId = int.Parse(User.FindFirst("UserId")!.Value);
            
            var partner = await _context.DeliveryPartners
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (partner == null) return BadRequest(new { Success = false, Message = "Delivery partner profile not found." });

            var activeStatuses = new List<string> { "Preparing", "ReadyForPickup", "PickedUp", "OutForDelivery" };

            var orders = await _context.Orders
                .Where(o => o.DeliveryPartnerId == partner.DeliveryPartnerId && activeStatuses.Contains(o.OrderStatus))
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderDate,
                    o.TotalAmount,
                    o.PaymentMethod,
                    o.PaymentStatus,
                    o.OrderStatus,
                    o.DeliveryAddress
                })
                .ToListAsync();

            return Ok(orders);
        }
    
 //ACCEPT
 [HttpPut("assignments/{id}/accept")]

public async Task<IActionResult> AcceptDeliveryAssignment(int id)
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var partner = await _context.DeliveryPartners
        .FirstOrDefaultAsync(p => p.UserId == userId);

    if (partner == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Delivery partner not found."
        });
    }

    var assignment = await _context.DeliveryAssignments
        .FirstOrDefaultAsync(a =>
            a.AssignmentId == id &&
            a.DeliveryPartnerId == partner.DeliveryPartnerId);

    if (assignment == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Delivery assignment not found."
        });
    }

    if (assignment.AssignmentStatus != "Assigned")
    {
        return BadRequest(new
        {
            Success = false,
            Message = "This delivery assignment has already been processed."
        });
    }
    if (assignment.ResponseDeadline.HasValue &&
    DateTime.Now > assignment.ResponseDeadline.Value)
{
    assignment.AssignmentStatus = "Expired";

    await _context.SaveChangesAsync();

    return BadRequest(new
    {
        Success = false,
        Message = "This delivery assignment has expired."
    });
}

    var order = await _context.Orders
        .FirstOrDefaultAsync(o => o.OrderId == assignment.OrderId);

    if (order == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Order not found."
        });
    }
    order.OrderStatus = "Assigned";

    assignment.AssignmentStatus = "Accepted";
    assignment.RespondedAt = DateTime.Now;

    order.DeliveryPartnerId = partner.DeliveryPartnerId;

    partner.AvailabilityStatus = "Busy";
    var customer = await _context.Customers
    .FirstOrDefaultAsync(c => c.CustomerId == order.CustomerId);

    await _context.SaveChangesAsync();
    if (customer != null)
{
    _notificationService.SendNotification(
        customer.FirstName + " " + customer.LastName,
        $"Delivery partner has accepted your order.\n" +
        $"Order ID : {order.OrderId}\n" +
        $"Partner : {partner.FirstName} {partner.LastName}\n" +
        $"The order will be picked up shortly.");
}

    return Ok(new
    {
        Success = true,
        Message = "Delivery assignment accepted successfully."
    });
}

// REJECT ASSIGNED ORDER (With Auto-Reassign)

[HttpPut("assignments/{id}/reject")]
public async Task<IActionResult> RejectDeliveryAssignment(int id)
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var partner = await _context.DeliveryPartners
        .FirstOrDefaultAsync(p => p.UserId == userId);

    if (partner == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Delivery partner not found."
        });
    }

    var assignment = await _context.DeliveryAssignments
        .FirstOrDefaultAsync(a =>
            a.AssignmentId == id &&
            a.DeliveryPartnerId == partner.DeliveryPartnerId);

    if (assignment == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Delivery assignment not found."
        });
    }

    // Only pending assignments can be rejected
    if (assignment.AssignmentStatus != "Assigned")
    {
        return BadRequest(new
        {
            Success = false,
            Message = "This delivery assignment has already been processed."
        });
    }

    // Partner must respond before the assignment expires
    if (assignment.ResponseDeadline.HasValue &&
        DateTime.Now > assignment.ResponseDeadline.Value)
    {
        assignment.AssignmentStatus = "Expired";

        await _context.SaveChangesAsync();

        return BadRequest(new
        {
            Success = false,
            Message = "This delivery assignment has expired."
        });
    }

    var order = await _context.Orders
        .FirstOrDefaultAsync(o => o.OrderId == assignment.OrderId);

    if (order == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Order not found."
        });
    }

    // The order must still be in a stage where reassignment is possible
    if (order.OrderStatus != "Preparing" &&
        order.OrderStatus != "ReadyForPickup")
    {
        return BadRequest(new
        {
            Success = false,
            Message = "This order is no longer available for delivery reassignment."
        });
    }

    var restaurant = await _context.Restaurants
        .FirstOrDefaultAsync(r =>
            r.RestaurantId == order.RestaurantId);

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

    using var transaction =
        await _context.Database.BeginTransactionAsync();

    try
    {
        assignment.AssignmentStatus = "Rejected";
        assignment.RespondedAt = DateTime.Now;

       var nextPartner =
    await _deliveryAssignmentService
        .FindNextAvailablePartnerAsync(
            order.OrderId,
            restaurant,
            partner.DeliveryPartnerId);

        if (nextPartner != null)
        {
            order.DeliveryPartnerId =
                nextPartner.DeliveryPartnerId;

            var newAssignment = new DeliveryAssignment
            {
                OrderId = order.OrderId,
                DeliveryPartnerId = nextPartner.DeliveryPartnerId,
                AssignmentStatus = "Assigned",
                AssignedAt = DateTime.Now,
                ResponseDeadline = DateTime.Now.AddMinutes(
                    settings.DeliveryPartnerResponseTimeoutMinutes)
            };

            _context.DeliveryAssignments.Add(newAssignment);
        }

        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        if (nextPartner != null)
        {
            _notificationService.SendNotification(
                nextPartner.FirstName + " " + nextPartner.LastName,
                $"A delivery request has been assigned to you.\n" +
                $"Order ID : {order.OrderId}\n" +
                $"Restaurant : {restaurant.RestaurantName}\n" +
                $"Please accept or reject the request.");
        }

        return Ok(new
        {
            Success = true,
            Message = nextPartner != null
                ? "Delivery assignment rejected. A request has been sent to the next available delivery partner."
                : "Delivery assignment rejected. No other delivery partners are currently available."
        });
    }
    catch
    {
        await transaction.RollbackAsync();
        throw;
    }
}


// PICK UP 

[HttpPut("orders/{id}/pickup")]

public async Task<IActionResult> PickUpOrder(int id)
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var partner = await _context.DeliveryPartners
        .FirstOrDefaultAsync(p => p.UserId == userId);

    if (partner == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Delivery partner not found."
        });
    }

  var assignment = await _context.DeliveryAssignments
    .FirstOrDefaultAsync(a =>
        a.AssignmentId == id &&
        a.DeliveryPartnerId == partner.DeliveryPartnerId);

if (assignment == null)
{
    return NotFound(new
    {
        Success = false,
        Message = "Delivery assignment not found or not assigned to you."
    });
}
if (assignment.AssignmentStatus != "Accepted")
{
    return BadRequest(new
    {
        Success = false,
        Message = "You must accept the delivery assignment before picking up the order."
    });
}

var order = await _context.Orders
    .FirstOrDefaultAsync(o => o.OrderId == assignment.OrderId);

if (order == null)
{
    return NotFound(new
    {
        Success = false,
        Message = "Order not found."
    });
}

    if (order.OrderStatus != "ReadyForPickup")
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Food must be marked 'Ready' by the restaurant before you can pick it up."
        });
    }

    order.OrderStatus = "PickedUp";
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

    var customer = await _context.Customers
        .FirstOrDefaultAsync(c => c.CustomerId == order.CustomerId);
   

int remainingMinutes =
    await CalculateTravelMinutes(order, restaurant);
    
    await _context.SaveChangesAsync();

   if (customer != null)
{
    _notificationService.SendNotification(
        customer.FirstName + " " + customer.LastName,
        $"Your order has been picked up!\n\n" +
        $"Order ID : {order.OrderId}\n" +
        $"Delivery Partner : {partner.FirstName} {partner.LastName}\n" +
        $"Contact Number : {partner.ContactNumber}\n" +
        $"Estimated Arrival : {remainingMinutes} minutes.\n\n" +
        $"Your order is on its way.");
}

    return Ok(new
    {
        Success = true,
        Message = "You have picked up the order."
    });
}


// UPDATE STATUS (OutForDelivery)

[HttpPut("orders/{id}/out-for-delivery")]

public async Task<IActionResult> OutForDelivery(int id)
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var partner = await _context.DeliveryPartners
        .FirstOrDefaultAsync(p => p.UserId == userId);

    if (partner == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Delivery partner not found."
        });
    }

    var assignment = await _context.DeliveryAssignments
    .FirstOrDefaultAsync(a =>
        a.AssignmentId == id &&
        a.DeliveryPartnerId == partner.DeliveryPartnerId);

if (assignment == null)
{
    return NotFound(new
    {
        Success = false,
        Message = "Delivery assignment not found or not assigned to you."
    });
}
if (assignment.AssignmentStatus != "Accepted")
{
    return BadRequest(new
    {
        Success = false,
        Message = "You must accept the delivery assignment before proceeding."
    });
}

var order = await _context.Orders
    .FirstOrDefaultAsync(o => o.OrderId == assignment.OrderId);

if (order == null)
{
    return NotFound(new
    {
        Success = false,
        Message = "Order not found."
    });
}

    if (order.OrderStatus != "PickedUp")
    {
        return BadRequest(new
        {
            Success = false,
            Message = "You must pick up the order first."
        });
    }

    order.OrderStatus = "OutForDelivery";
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

     var customer = await _context.Customers
    .FirstOrDefaultAsync(c => c.CustomerId == order.CustomerId);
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

int travelMinutes =
    await CalculateTravelMinutes(order, restaurant);
int remainingMinutes = Math.Max(
    settings.MinimumDeliveryTimeMinutes,
    travelMinutes / 2);
    await _context.SaveChangesAsync();

  if (customer != null)
{
    _notificationService.SendNotification(
        customer.FirstName + " " + customer.LastName,
        $"Your delivery partner is nearby!\n\n" +
        $"Order ID : {order.OrderId}\n" +
        $"Delivery Partner : {partner.FirstName} {partner.LastName}\n" +
        $"Contact Number : {partner.ContactNumber}\n" +
        $"Estimated Arrival : {remainingMinutes} minutes.\n\n" +
        $"Please keep your delivery OTP ready.");
}

    return Ok(new
    {
        Success = true,
        Message = "Order is now out for delivery."
    });
}


// DELIVER ORDER

[HttpPut("orders/{id}/deliver")]

public async Task<IActionResult> DeliverOrder(int id, VerifyOtpRequest request)
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var partner = await _context.DeliveryPartners
        .FirstOrDefaultAsync(p => p.UserId == userId);

    if (partner == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Delivery partner not found."
        });
    }
    var assignment = await _context.DeliveryAssignments
    .FirstOrDefaultAsync(a =>
        a.OrderId == id &&
        a.DeliveryPartnerId == partner.DeliveryPartnerId &&
        a.AssignmentStatus == "Accepted");
    if (assignment == null)
{
    return BadRequest(new
    {
        Success = false,
        Message = "No accepted delivery assignment found for this order."
    });
}
    var order = await _context.Orders
        .FirstOrDefaultAsync(o =>
            o.OrderId == id &&
            o.DeliveryPartnerId == partner.DeliveryPartnerId);

    if (order == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Order not assigned to you."
        });
    }

    if (order.OrderStatus != "OutForDelivery")
    {
        return BadRequest(new
        {
            Success = false,
            Message = "The order must be out for delivery before it can be marked as delivered."
        });
    }
    

    if (order.DeliveryOTP != request.Otp)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Invalid OTP."
        });
    }

    order.OrderStatus = "Delivered";
assignment.AssignmentStatus = "Completed";
partner.AvailabilityStatus = "Available";

    if (order.PaymentMethod == "Cash On Delivery")
    {
        order.PaymentStatus = "Paid";
    }

    var customer = await _context.Customers
        .FirstOrDefaultAsync(c => c.CustomerId == order.CustomerId);

    await _context.SaveChangesAsync();

    if (customer != null)
    {
        _notificationService.SendNotification(
            customer.FirstName + " " + customer.LastName,
            $"Your order has been delivered successfully!\n\n" +
            $"Order ID : {order.OrderId}\n" +
            $"Delivered By : {partner.FirstName} {partner.LastName}\n\n" +
            $"Thank you for ordering with us.\n" +
            $"Please rate your restaurant and delivery experience.");
    }

    return Ok(new
    {
        Success = true,
        Message = "Order delivered successfully."
    });
}
        

//CANCEL (Auto-reassign) 
[HttpPut("assignments/{id}/cancel")]
public async Task<IActionResult> CancelDeliveryAssignment(
    int id,
    CancelDeliveryAssignmentRequest request)
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var partner = await _context.DeliveryPartners
        .FirstOrDefaultAsync(p => p.UserId == userId);

    if (partner == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Delivery partner not found."
        });
    }

    var assignment = await _context.DeliveryAssignments
        .FirstOrDefaultAsync(a =>
            a.AssignmentId == id &&
            a.DeliveryPartnerId == partner.DeliveryPartnerId);

    if (assignment == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Delivery assignment not found."
        });
    }

    // Can cancel only after accepting
    if (assignment.AssignmentStatus != "Accepted")
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Only accepted assignments can be cancelled."
        });
    }

    var order = await _context.Orders
        .FirstOrDefaultAsync(o => o.OrderId == assignment.OrderId);

    if (order == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Order not found."
        });
    }

    // Cancellation is not allowed after pickup
    if (order.OrderStatus == "PickedUp" ||
        order.OrderStatus == "OutForDelivery" ||
        order.OrderStatus == "Delivered")
    {
        return BadRequest(new
        {
            Success = false,
            Message = "You cannot cancel after picking up the order."
        });
    }

    if (request.CancellationReason ==
        DeliveryPartnerCancellationReason.Other &&
        string.IsNullOrWhiteSpace(request.OtherReason))
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Please specify the cancellation reason."
        });
    }

    var restaurant = await _context.Restaurants
        .FirstOrDefaultAsync(r =>
            r.RestaurantId == order.RestaurantId);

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

    using var transaction =
        await _context.Database.BeginTransactionAsync();

    try
    {
        // Cancel current assignment
        assignment.AssignmentStatus = "CancelledByPartner";

        assignment.CancellationReason =
            request.CancellationReason ==
            DeliveryPartnerCancellationReason.Other
                ? request.OtherReason!
                : request.CancellationReason.ToString();

        assignment.RespondedAt = DateTime.Now;

        // Current partner becomes available again
        partner.AvailabilityStatus = "Available";

        // Find another eligible partner.
        // Explicitly exclude the partner who just cancelled.
        var nextPartner =
            await _deliveryAssignmentService
                .FindNextAvailablePartnerAsync(
                    order.OrderId,
                    restaurant,
                    partner.DeliveryPartnerId);

        if (nextPartner != null)
        {
            order.DeliveryPartnerId =
                nextPartner.DeliveryPartnerId;

            var newAssignment = new DeliveryAssignment
            {
                OrderId = order.OrderId,
                DeliveryPartnerId =
                    nextPartner.DeliveryPartnerId,
                AssignmentStatus = "Assigned",
                AssignedAt = DateTime.Now,
                ResponseDeadline = DateTime.Now.AddMinutes(
                    settings.DeliveryPartnerResponseTimeoutMinutes)
            };

            _context.DeliveryAssignments.Add(newAssignment);
        }
        else
        {
            // No replacement partner is currently available
            order.DeliveryPartnerId = null;
        }

        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        // Notification happens after the database transaction succeeds
        if (nextPartner != null)
        {
            _notificationService.SendNotification(
                nextPartner.FirstName + " " +
                nextPartner.LastName,
                $"A delivery request has been assigned to you.\n" +
                $"Order ID : {order.OrderId}\n" +
                $"Restaurant : {restaurant.RestaurantName}\n" +
                $"Please accept or reject the request.");
        }

        return Ok(new
        {
            Success = true,
            Message = nextPartner != null
                ? "Delivery assignment cancelled. A request has been sent to the next available delivery partner."
                : "Delivery assignment cancelled. No other eligible delivery partners are currently available within the assignment radius."
        });
    }
    catch
    {
        await transaction.RollbackAsync();
        throw;
    }
}

[HttpPut("availability")]

public async Task<IActionResult> UpdateAvailability(UpdateAvailabilityRequest request)
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var partner = await _context.DeliveryPartners
        .FirstOrDefaultAsync(d => d.UserId == userId);

    if (partner == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Delivery partner not found."
        });
    }

    // Busy status is managed by the system
    if (partner.AvailabilityStatus == "Busy")
    {
        return BadRequest(new
        {
            Success = false,
            Message = "You cannot change your availability while handling an active delivery."
        });
    }

    // Allow only Available and Offline
    if (request.AvailabilityStatus != "Available" &&
        request.AvailabilityStatus != "Offline")
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Only 'Available' and 'Offline' statuses can be updated manually."
        });
    }

    // Prevent updating to the same status
    if (partner.AvailabilityStatus == request.AvailabilityStatus)
    {
        return BadRequest(new
        {
            Success = false,
            Message = $"You are already {partner.AvailabilityStatus.ToLower()}."
        });
    }

    partner.AvailabilityStatus = request.AvailabilityStatus;

    await _context.SaveChangesAsync();

    return Ok(new
    {
        Success = true,
        Message = $"Availability updated to {partner.AvailabilityStatus}."
    });
}

//Delivery Issues
[HttpPost("assignments/{assignmentId}/issues")]
public async Task<IActionResult> ReportDeliveryPartnerIssue(
    int assignmentId,
    ReportSupportIssueRequest request)
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var partner = await _context.DeliveryPartners
        .FirstOrDefaultAsync(p => p.UserId == userId);

    if (partner == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Delivery partner not found."
        });
    }

    var allowedTypes = new[]
    {
        IssueType.CustomerUnavailable,
        IssueType.IncorrectAddress,
        IssueType.RestaurantPickupIssue,
        IssueType.UnableToDeliver,
        IssueType.CustomerBehaviour,
        IssueType.VehicleIssue,
        IssueType.Other
    };

    if (!allowedTypes.Contains(request.IssueType))
    {
        return BadRequest(new
        {
            Success = false,
            Message = "This issue type is not available for delivery partners."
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

    // Find the assignment and make sure it belongs to this partner
    var assignment = await _context.DeliveryAssignments
        .FirstOrDefaultAsync(a =>
            a.AssignmentId == assignmentId &&
            a.DeliveryPartnerId == partner.DeliveryPartnerId);

    if (assignment == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Delivery assignment not found."
        });
    }

    // Get OrderId from the assignment
    var orderId = assignment.OrderId;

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

    var issue = new SupportIssue
    {
        OrderId = orderId,
        ReportedByUserId = userId,
        IssueType = request.IssueType,
        Description = request.Description.Trim(),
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
        AssignmentId = assignmentId,
        OrderId = orderId,
        IssueType = issue.IssueType.ToString(),
        Status = issue.Status.ToString()
    });
}
//View Feedback    
 [HttpGet("feedback")]
public async Task<IActionResult> GetDeliveryFeedback()
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var partner = await _context.DeliveryPartners
        .FirstOrDefaultAsync(p => p.UserId == userId);

    if (partner == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Delivery partner not found."
        });
    }

    var feedbacks = await _context.Feedbacks
        .Where(f => f.DeliveryPartnerId == partner.DeliveryPartnerId)
        .Join(_context.Customers,
            f => f.CustomerId,
            c => c.CustomerId,
            (f, c) => new
            {
                CustomerName = c.FirstName + " " + c.LastName,
                f.DeliveryRating,
                Rating = new string('⭐', f.DeliveryRating),
                f.Review,
                f.CreatedAt
            })
        .OrderByDescending(f => f.CreatedAt)
        .ToListAsync();

    return Ok(new
    {
        Success = true,
        DeliveryPartner = partner.FirstName + " " + partner.LastName,
        AverageRating = partner.DeliveryPartnerRating,
        TotalRatings = partner.TotalRatings,
        Feedback = feedbacks
    });
}
        // HAVERSINE 
        
        private double CalculateDistance(decimal lat1, decimal lon1, decimal lat2, decimal lon2)
        {
            var R = 6371; 
            
            // Cast decimals to doubles 
            double dLat1 = (double)lat1;
            double dLon1 = (double)lon1;
            double dLat2 = (double)lat2;
            double dLon2 = (double)lon2;

            var dLat = ToRadians(dLat2 - dLat1);
            var dLon = ToRadians(dLon2 - dLon1);
            
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) + 
                    Math.Cos(ToRadians(dLat1)) * Math.Cos(ToRadians(dLat2)) * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
                    
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c; 
        }

        private double ToRadians(double val) => (Math.PI / 180) * val;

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