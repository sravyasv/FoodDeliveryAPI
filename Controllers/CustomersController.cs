using FoodDeliveryAPI.Data;
using FoodDeliveryAPI.DTOs;
using FoodDeliveryAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FoodDeliveryAPI.Services;
using FoodDeliveryAPI.Services.Interfaces;
using FoodDeliveryAPI.Utilities;
using FoodDeliveryAPI.Enums;


namespace FoodDeliveryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Customer")]
    public class CustomersController : ControllerBase
    {
        private readonly FoodDeliveryDbContext _context;
        private readonly NotificationService _notificationService;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;

   public CustomersController(
    FoodDeliveryDbContext context,
    NotificationService notificationService,
    IEmailService emailService,
    IConfiguration configuration)
{
    _context = context;
    _notificationService = notificationService;
    _emailService = emailService;
    _configuration = configuration;
}
// Customer Registration
[AllowAnonymous]
[HttpPost("register")]
public async Task<IActionResult> Register(CustomerRegisterRequest request)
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
            Role = "Customer",
            IsActive = true,
            CreatedAt = DateTime.Now
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        Customer customer = new Customer
        {
            UserId = user.UserId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            ContactNumber = request.ContactNumber,
            HouseNo = request.HouseNo,
            Street = request.Street,
            Area = request.Area,
            City = request.City,
            State = request.State,
            Pincode = request.Pincode,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            CreatedAt = DateTime.Now
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        return Ok(new
        {
            Success = true,
            Message = "Customer registered successfully."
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

// Browse Restaurants

[HttpGet("restaurants")]
public async Task<IActionResult> GetRestaurants(string? search)
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var customer = await _context.Customers
        .FirstOrDefaultAsync(c => c.UserId == userId);

    if (customer == null)
        return NotFound(new { Success = false, Message = "Customer not found." });
    
    var settings = await _context.PlatformSettings.FirstOrDefaultAsync();

if (settings == null)
{
    return StatusCode(500, new
    {
        Success = false,
        Message = "Platform settings not found."
    });
}

double maxDistance = Convert.ToDouble(settings.RestaurantSearchRadius);



    var restaurants = await _context.Restaurants
        .Where(r => r.ApprovalStatus == "Approved" && r.IsActive)
        .ToListAsync();

    restaurants = restaurants
        .Where(r =>
            CalculateDistance(
                (double)customer.Latitude,
                (double)customer.Longitude,
                (double)r.Latitude,
                (double)r.Longitude) <= maxDistance)
        .ToList();

    if (!string.IsNullOrWhiteSpace(search))
    {
        search = search.Trim().ToLower();

        var nearbyRestaurantIds = restaurants
            .Select(r => r.RestaurantId)
            .ToList();

        var matchingCuisineRestaurantIds = await _context.Cuisines
            .Where(c => nearbyRestaurantIds.Contains(c.RestaurantId) &&
                        c.CuisineName.ToLower().Contains(search))
            .Select(c => c.RestaurantId)
            .Distinct()
            .ToListAsync();

        var matchingMenuRestaurantIds = await _context.MenuItems
            .Where(m => nearbyRestaurantIds.Contains(m.RestaurantId) &&
                        m.ItemName.ToLower().Contains(search))
            .Select(m => m.RestaurantId)
            .Distinct()
            .ToListAsync();

        restaurants = restaurants
            .Where(r =>
                r.RestaurantName.ToLower().Contains(search) ||
                r.City.ToLower().Contains(search) ||
                r.Location.ToLower().Contains(search) ||
                matchingCuisineRestaurantIds.Contains(r.RestaurantId) ||
                matchingMenuRestaurantIds.Contains(r.RestaurantId))
            .ToList();
    }

    var result = new List<object>();

    foreach (var restaurant in restaurants)
    {
        var cuisines = await _context.Cuisines
            .Where(c => c.RestaurantId == restaurant.RestaurantId)
            .Select(c => c.CuisineName)
            .ToListAsync();

        double distance = CalculateDistance(
            (double)customer.Latitude,
            (double)customer.Longitude,
            (double)restaurant.Latitude,
            (double)restaurant.Longitude);

        result.Add(new
        {
            restaurant.RestaurantId,
            restaurant.RestaurantName,
            restaurant.Location,
            restaurant.City,
            restaurant.ContactNumber,
            restaurant.RestaurantRating,
            restaurant.TotalRatings,
            restaurant.OpeningTime,
            restaurant.ClosingTime,
            restaurant.IsAcceptingOrders,
            restaurant.PreparationTime,
            DistanceInKm = Math.Round(distance, 2),
            Cuisines = cuisines
        });
    }

    return Ok(new
    {
        Success = true,
        Restaurants = result
    });
}

    // Restaurant Menu
[HttpGet("restaurants/{restaurantId}")]
public async Task<IActionResult> GetRestaurantDetails(
    int restaurantId,
    double? minRating,
    bool? isVegetarian)
{
    var restaurant = await _context.Restaurants
        .FirstOrDefaultAsync(r =>
            r.RestaurantId == restaurantId &&
            r.ApprovalStatus == "Approved" &&
            r.IsActive);

    if (restaurant == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Restaurant not found."
        });
    }

    var cuisines = await _context.Cuisines
        .Where(c => c.RestaurantId == restaurantId)
        .Select(c => new
        {
            c.CuisineId,
            c.CuisineName
        })
        .ToListAsync();

    var menuItems = await (
        from m in _context.MenuItems
        join c in _context.Cuisines
            on m.CuisineId equals c.CuisineId
        where m.RestaurantId == restaurantId
        select new
        {
            m.MenuItemId,
            m.ItemName,
            m.Description,
            m.Price,
            m.AvailabilityStatus,
            m.ImageUrl,
            m.IsVegetarian,
            Cuisine = c.CuisineName,

            FoodRating = _context.MenuItemRatings
                .Where(r =>
                    _context.OrderItems.Any(oi =>
                        oi.OrderItemId == r.OrderItemId &&
                        oi.MenuItemId == m.MenuItemId))
                .Select(r => (double?)r.Rating)
                .Average()
        })
        .ToListAsync();

    // Filter by minimum rating
    if (minRating.HasValue)
    {
        menuItems = menuItems
            .Where(m =>
                m.FoodRating.HasValue &&
                m.FoodRating.Value >= minRating.Value)
            .ToList();
    }

    // Filter by vegetarian / non-vegetarian
    if (isVegetarian.HasValue)
    {
        menuItems = menuItems
            .Where(m =>
                m.IsVegetarian == isVegetarian.Value)
            .ToList();
    }

    return Ok(new
    {
        Success = true,

        Restaurant = new
        {
            restaurant.RestaurantId,
            restaurant.RestaurantName,
            restaurant.Location,
            restaurant.City,
            restaurant.ContactNumber,
            restaurant.RestaurantRating,
            restaurant.PreparationTime,
            restaurant.OpeningTime,
            restaurant.ClosingTime,
            restaurant.IsAcceptingOrders
        },

        MenuItems = menuItems
    });
}
    //ADD to Cart
    [HttpPost("cart/add")]
public async Task<IActionResult> AddToCart(AddToCartRequest request)
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var customer = await _context.Customers
        .FirstOrDefaultAsync(c => c.UserId == userId);

    if (customer == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Customer not found."
        });
    }

    var menuItem = await _context.MenuItems
        .FirstOrDefaultAsync(m =>
            m.MenuItemId == request.MenuItemId &&
            m.RestaurantId == request.RestaurantId);

    if (menuItem == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Menu item not found."
        });
    }
    if(menuItem.AvailabilityStatus == "OutOfStock")
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Menu item is currently out of stock."
                });
            }
    var restaurant = await _context.Restaurants
    .FirstOrDefaultAsync(r => r.RestaurantId == request.RestaurantId);

if (restaurant == null || !restaurant.IsActive)
{
    return BadRequest(new
    {
        Success = false,
        Message = "Restaurant is unavailable."
    });
}

    // Check if customer already has a cart
    var cart = await _context.Carts
        .FirstOrDefaultAsync(c =>
            c.CustomerId == customer.CustomerId);

    // Cart belongs to another restaurant
    if (cart != null && cart.RestaurantId != request.RestaurantId)
    {
        return BadRequest(new
        {
            Success = false,
            ReplaceCart = true,
            Message = "Your cart contains items from another restaurant. Replace your current cart to continue."
        });
    }

    // Create new cart if none exists
    if (cart == null)
    {
        cart = new Cart
        {
            CustomerId = customer.CustomerId,
            RestaurantId = request.RestaurantId,
            CreatedAt = DateTime.Now
        };

        _context.Carts.Add(cart);
        await _context.SaveChangesAsync();
    }

    // Check if item already exists in cart
    var existingItem = await _context.CartItems
        .FirstOrDefaultAsync(ci =>
            ci.CartId == cart.CartId &&
            ci.MenuItemId == request.MenuItemId);

    if (existingItem != null)
    {
        existingItem.Quantity += request.Quantity;
        existingItem.TotalPrice =
            existingItem.Quantity * existingItem.UnitPrice;
    }
    else
    {
        CartItem cartItem = new CartItem
        {
            CartId = cart.CartId,
            MenuItemId = request.MenuItemId,
            Quantity = request.Quantity,
            UnitPrice = menuItem.Price,
            TotalPrice = menuItem.Price * request.Quantity
        };

        _context.CartItems.Add(cartItem);
    }

    await _context.SaveChangesAsync();

    return Ok(new
    {
        Success = true,
        Message = "Item added to cart successfully."
    });
}

    //View cART
        [HttpGet("cart")]
        public async Task<IActionResult> ViewCart()
        {
            var userId = int.Parse(User.FindFirst("UserId")!.Value);

            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (customer == null)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Customer not found."
                });
            }

            var cart = await _context.Carts
                .FirstOrDefaultAsync(c => c.CustomerId == customer.CustomerId);

            if (cart == null)
            {
                return Ok(new
                {
                    Success = true,
                    Message = "Your cart is empty."
                });
            }

            var restaurant = await _context.Restaurants
                .FirstOrDefaultAsync(r => r.RestaurantId == cart.RestaurantId);

            var items = await _context.CartItems
                .Where(ci => ci.CartId == cart.CartId)
                .Join(_context.MenuItems,
                    ci => ci.MenuItemId,
                    mi => mi.MenuItemId,
                    (ci, mi) => new
                    {
                        ci.CartItemId,
                        mi.MenuItemId,
                        mi.ItemName,
                        ci.Quantity,
                        ci.UnitPrice,
                        ci.TotalPrice
                    })
                .ToListAsync();

            var subtotal = items.Sum(i => i.TotalPrice);

            return Ok(new
            {
                CartId = cart.CartId,
                Restaurant = restaurant?.RestaurantName,
                Items = items,
                Subtotal = subtotal
            });
        }

    //Update Cart
        [HttpPut("cart/update")]
        public async Task<IActionResult> UpdateCart(UpdateCartRequest request)
        {
            var userId = int.Parse(User.FindFirst("UserId")!.Value);

            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (customer == null)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Customer not found."
                });
            }

            var cartItem = await _context.CartItems
                .Join(_context.Carts,
                    ci => ci.CartId,
                    c => c.CartId,
                    (ci, c) => new { CartItem = ci, Cart = c })
                .Where(x =>
                    x.Cart.CustomerId == customer.CustomerId &&
                    x.CartItem.CartItemId == request.CartItemId)
                .FirstOrDefaultAsync();

            if (cartItem == null)
            {
                return NotFound(new
                {
                    Success = false,
                    Message = "Cart item not found."
                });
            }

            if (request.Quantity <= 0)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Quantity must be greater than zero."
                });
            }

            cartItem.CartItem.Quantity = request.Quantity;
            cartItem.CartItem.TotalPrice =
                cartItem.CartItem.UnitPrice * request.Quantity;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Success = true,
                Message = "Cart updated successfully."
            });
        }

     //Remove item from cart 
        [HttpDelete("cart/remove/{cartItemId}")]
        public async Task<IActionResult> RemoveFromCart(int cartItemId)
        {
            var userId = int.Parse(User.FindFirst("UserId")!.Value);

            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (customer == null)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Customer not found."
                });
            }

            var cartItem = await _context.CartItems
                .Join(_context.Carts,
                    ci => ci.CartId,
                    c => c.CartId,
                    (ci, c) => new { CartItem = ci, Cart = c })
                .Where(x =>
                    x.Cart.CustomerId == customer.CustomerId &&
                    x.CartItem.CartItemId == cartItemId)
                .FirstOrDefaultAsync();

            if (cartItem == null)
            {
                return NotFound(new
                {
                    Success = false,
                    Message = "Cart item not found."
                });
            }

            _context.CartItems.Remove(cartItem.CartItem);
            await _context.SaveChangesAsync();

            // If the cart has no more items, remove the cart as well
            var remainingItems = await _context.CartItems
                .AnyAsync(ci => ci.CartId == cartItem.Cart.CartId);

            if (!remainingItems)
            {
                _context.Carts.Remove(cartItem.Cart);
                await _context.SaveChangesAsync();
            }

            return Ok(new
            {
                Success = true,
                Message = "Item removed from cart successfully."
            });
        }
  
// CHECKOUT

[HttpPost("checkout")]
public async Task<IActionResult> Checkout(CheckoutRequest request)
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var customer = await _context.Customers
        .FirstOrDefaultAsync(c => c.UserId == userId);

    if (customer == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Customer not found."
        });
    }

    var cart = await _context.Carts
        .FirstOrDefaultAsync(c => c.CustomerId == customer.CustomerId);

    if (cart == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Cart is empty."
        });
    }

    var cartItems = await _context.CartItems
        .Where(c => c.CartId == cart.CartId)
        .ToListAsync();

    if (!cartItems.Any())
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Cart is empty."
        });
    }

    decimal subtotal = cartItems.Sum(x => x.TotalPrice);

    decimal discount = 0;
    int? couponId = null;

    if (!string.IsNullOrWhiteSpace(request.CouponCode))
    {
        var coupon = await _context.Coupons.FirstOrDefaultAsync(c =>
            c.CouponCode == request.CouponCode &&
            c.IsActive);

        if (coupon == null)
        {
            return BadRequest(new
            {
                Success = false,
                Message = "Invalid coupon."
            });
        }

        if (DateTime.Today < coupon.StartDate ||
            DateTime.Today > coupon.ExpiryDate)
        {
            return BadRequest(new
            {
                Success = false,
                Message = "Coupon expired."
            });
        }

        if (subtotal < coupon.MinimumOrderAmount)
        {
            return BadRequest(new
            {
                Success = false,
                Message = "Minimum order amount not reached."
            });
        }

        couponId = coupon.CouponId;

        if (coupon.DiscountType == "Flat")
        {
            discount = coupon.DiscountValue;
        }
        else
        {
            discount = subtotal * coupon.DiscountValue / 100;

            if (discount > coupon.MaximumDiscount)
            {
                discount = coupon.MaximumDiscount;
            }
        }
    }

    var restaurant = await _context.Restaurants
        .FirstOrDefaultAsync(r => r.RestaurantId == cart.RestaurantId);

        if (restaurant == null)
    {
        return BadRequest(new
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
            Message = "Restaurant is unavailable."
        });
    }

    double distance = CalculateDistance(
        (double)restaurant.Latitude,
        (double)restaurant.Longitude,
        (double)request.Latitude,
        (double)request.Longitude);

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

double averageSpeed =
    Convert.ToDouble(settings.AverageDeliverySpeed);

if (averageSpeed <= 0)
{
    return StatusCode(500, new
    {
        Success = false,
        Message = "Average delivery speed must be greater than zero."
    });
}

double travelTime =
    (distance / averageSpeed) * 60;

    int estimatedMinutes =
        restaurant.PreparationTime +
        (int)Math.Ceiling(travelTime);

 decimal deliveryFee =
    settings.BaseDeliveryFee +
    ((decimal)distance * settings.DeliveryFeePerKm);

deliveryFee = Math.Max(
    deliveryFee,
    settings.MinimumDeliveryFee);

deliveryFee = Math.Min(
    deliveryFee,
    settings.MaximumDeliveryFee);

deliveryFee = Math.Round(deliveryFee, 0);

 decimal platformFee =
    subtotal * settings.PlatformFeePercentage / 100;
    platformFee = Math.Round(platformFee, 0);

    decimal totalAmount = subtotal - discount + deliveryFee + platformFee + request.TipAmount;

    var checkout = await _context.Checkouts.FirstOrDefaultAsync(c => c.CustomerId == customer.CustomerId);

    if (checkout == null)
    {
        checkout = new Checkout
        {
            CustomerId = customer.CustomerId
        };

        _context.Checkouts.Add(checkout);
    }
Console.WriteLine($"Restaurant Lat: {restaurant.Latitude}");
Console.WriteLine($"Restaurant Lon: {restaurant.Longitude}");
Console.WriteLine($"Customer Lat: {request.Latitude}");
Console.WriteLine($"Customer Lon: {request.Longitude}");
Console.WriteLine($"Distance: {distance}");
Console.WriteLine($"Travel Time: {travelTime}");
Console.WriteLine($"Preparation Time: {restaurant.PreparationTime}");
Console.WriteLine($"Estimated Minutes: {estimatedMinutes}");    

    checkout.RestaurantId = cart.RestaurantId;
    checkout.DeliveryAddress = request.DeliveryAddress;
    checkout.Latitude = request.Latitude;
    checkout.Longitude = request.Longitude;
    checkout.CouponId = couponId;
    checkout.TipAmount = request.TipAmount;
    checkout.Subtotal = subtotal;
    checkout.DiscountAmount = discount;
    checkout.DeliveryFee = deliveryFee;
    checkout.PlatformFee = platformFee;
    checkout.TotalAmount = totalAmount;
    checkout.EstimatedDeliveryTime = DateTime.Now.AddMinutes(estimatedMinutes);
    checkout.CreatedAt = DateTime.Now;

    await _context.SaveChangesAsync();

    return Ok(new
    {
        Success = true,
        Message = "Checkout created successfully.",

        Subtotal = subtotal,
        Discount = discount,
        DeliveryFee = deliveryFee,
        PlatformFee = platformFee,
        TipAmount = request.TipAmount,
        TotalAmount = totalAmount,
        EstimatedDeliveryTime = checkout.EstimatedDeliveryTime
    });
}


// VIEW CHECKOUT SUMMARY

[HttpGet("checkout")]
public async Task<IActionResult> GetCheckout()
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var customer = await _context.Customers
        .FirstOrDefaultAsync(c => c.UserId == userId);

    if (customer == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Customer not found."
        });
    }

    var checkout = await _context.Checkouts
        .FirstOrDefaultAsync(c => c.CustomerId == customer.CustomerId);

    if (checkout == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "No active checkout found."
        });
    }

    var restaurant = await _context.Restaurants
        .FirstOrDefaultAsync(r => r.RestaurantId == checkout.RestaurantId);

    var cart = await _context.Carts
        .FirstOrDefaultAsync(c => c.CustomerId == customer.CustomerId);

    var items = await _context.CartItems
        .Where(ci => ci.CartId == cart!.CartId)
        .Join(_context.MenuItems,
            ci => ci.MenuItemId,
            mi => mi.MenuItemId,
            (ci, mi) => new
            {
                mi.ItemName,
                ci.Quantity,
                ci.UnitPrice,
                ci.TotalPrice
            })
        .ToListAsync();

    return Ok(new
    {
        Success = true,

        Restaurant = restaurant == null ? null : new
        {
            restaurant.RestaurantId,
            restaurant.RestaurantName,
            restaurant.Location,
            restaurant.City
        },

        DeliveryAddress = checkout.DeliveryAddress,

        Items = items,

        PaymentSummary = new
        {
            checkout.Subtotal,
            Discount = checkout.DiscountAmount,
            checkout.DeliveryFee,
            checkout.PlatformFee,
            checkout.TipAmount,
            checkout.TotalAmount
        },

        EstimatedDeliveryTime = checkout.EstimatedDeliveryTime
    });
}  

//Place Order
[HttpPost("place-order")]
public async Task<IActionResult> PlaceOrder(PlaceOrderRequest request)
{
    using var transaction = await _context.Database.BeginTransactionAsync();

    try
    {
        var userId = int.Parse(User.FindFirst("UserId")!.Value);

        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (customer == null)
            return BadRequest("Customer not found.");

        var checkout = await _context.Checkouts
            .FirstOrDefaultAsync(c => c.CustomerId == customer.CustomerId);

        if (checkout == null)
            return BadRequest("Please complete checkout first.");
        
        var restaurant = await _context.Restaurants
            .FirstOrDefaultAsync(r => r.RestaurantId == checkout.RestaurantId);

        if (restaurant == null)
            return BadRequest("Restaurant not found.");
        if (!restaurant.IsActive)
        {
            return BadRequest(new
            {
                Success = false,
                Message = "Restaurant is unavailable."
            });
        }

        var currentTime = DateTime.Now.TimeOfDay;

        if (currentTime < restaurant.OpeningTime ||
            currentTime > restaurant.ClosingTime)
        {
            return BadRequest("Restaurant is currently closed.");
        }
         if (!restaurant.IsAcceptingOrders)
       {
        return BadRequest(new
        {
            Success = false,
            Message = "Restaurant is temporarily not accepting orders."
        });
      }

        var cart = await _context.Carts
            .FirstOrDefaultAsync(c => c.CustomerId == customer.CustomerId);

        if (cart == null)
            return BadRequest("Cart is empty.");
        var unavailableItems = await _context.CartItems
    .Where(c => c.CartId == cart.CartId)
    .Join(
        _context.MenuItems,
        ci => ci.MenuItemId,
        mi => mi.MenuItemId,
        (ci, mi) => new
        {
            mi.ItemName,
            mi.AvailabilityStatus
        })
    .Where(x => x.AvailabilityStatus == "OutOfStock")
    .ToListAsync();

if (unavailableItems.Any())
{
    return BadRequest(new
    {
        Success = false,
        Message = "Some items in your cart are currently out of stock.",
        Items = unavailableItems.Select(x => x.ItemName)
    }); 
}

        var cartItemsDetails = await _context.CartItems
            .Where(c => c.CartId == cart.CartId)
            .Join(_context.MenuItems,
                ci => ci.MenuItemId,
                mi => mi.MenuItemId,
                (ci, mi) => new
                {
                    ci.MenuItemId,
                    mi.ItemName,
                    ci.Quantity,
                    ci.UnitPrice,
                    ci.TotalPrice
                })
            .ToListAsync();

        if (!cartItemsDetails.Any())
            return BadRequest("Cart is empty.");

        Random random = new Random();
        var settings = await _context.PlatformSettings.FirstOrDefaultAsync();

    if (settings == null)
    {
        return StatusCode(500, new
        {
            Success = false,
            Message = "Platform settings not found."
        });
    }

decimal commissionPercentage = settings.PlatformCommissionPercentage;
decimal commissionAmount = checkout.Subtotal * commissionPercentage / 100;
decimal restaurantEarnings = checkout.Subtotal - commissionAmount;

        Order order = new Order
        {
            CustomerId = customer.CustomerId,
            RestaurantId = checkout.RestaurantId,
            CouponId = checkout.CouponId,
            DeliveryPartnerId = null,
            OrderDate = DateTime.Now,
            DeliveryAddress = checkout.DeliveryAddress,
            Latitude = checkout.Latitude,
            Longitude = checkout.Longitude,
            Subtotal = checkout.Subtotal,
            DiscountAmount = checkout.DiscountAmount,
            DeliveryFee = checkout.DeliveryFee,
            TipAmount = checkout.TipAmount,
            DeliveryPartnerEarnings = checkout.DeliveryFee + checkout.TipAmount,
            TotalAmount = checkout.TotalAmount,
            PlatformFee = checkout.PlatformFee,

            PlatformCommissionPercentage = commissionPercentage,
            PlatformCommissionAmount = commissionAmount,
            RestaurantEarnings = restaurantEarnings,

            PaymentMethod = request.PaymentMethod,
            PaymentStatus = request.PaymentMethod == "Cash On Delivery"
                                ? "Pending"
                                : "Paid",

            RestaurantResponse = "Pending",
            RestaurantResponseDeadline = DateTime.Now.AddMinutes(settings.RestaurantResponseTimeoutMinutes),
            OrderStatus = "Placed",

            EstimatedDeliveryTime = checkout.EstimatedDeliveryTime,

            DeliveryOTP = random.Next(1000, 9999)
        };

        _context.Orders.Add(order);

        await _context.SaveChangesAsync();
        
        // Using the newly created cartItemsDetails for the loop
        foreach (var item in cartItemsDetails)
        {
            _context.OrderItems.Add(new OrderItem
            {
                OrderId = order.OrderId,
                MenuItemId = item.MenuItemId,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                TotalPrice = item.TotalPrice
            });
        }

        if (cart != null)
        {
            _context.Carts.Remove(cart);
        }

        _context.Checkouts.Remove(checkout);

        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

       

try
{
    var menuItemsHtml = string.Join("", cartItemsDetails.Select(i =>
        $"<tr><td style='padding: 5px 0;'>{i.ItemName}</td>" +
        $"<td style='padding: 5px 0; text-align: center;'>{i.Quantity}</td></tr>"
    ));

    string customerEmailBody =
        EmailTemplateBuilder.BuildCustomerOrderConfirmation(
            customerName: customer.FirstName,
            orderId: order.OrderId,
            restaurantName: restaurant.RestaurantName,
            orderDate: order.OrderDate,
            menuItemsHtml: menuItemsHtml,
            totalAmount: order.TotalAmount,
            deliveryOtp: order.DeliveryOTP
        );

    string restaurantEmailBody =
        EmailTemplateBuilder.BuildRestaurantNewOrderNotification(
            restaurantName: restaurant.RestaurantName,
            orderId: order.OrderId,
            customerName: customer.FirstName,
            orderDate: order.OrderDate,
            menuItemsHtml: menuItemsHtml,
            totalAmount: order.TotalAmount
        );

    _notificationService.SendNotification(
        restaurant.RestaurantName,
        $"New Order Received!\n" +
        $"Order ID : {order.OrderId}\n" +
        $"Order Amount : ₹{order.TotalAmount}\n" +
        $"Please review and accept or reject the order."
    );

await _emailService.SendEmailAsync(
    _configuration["EmailSettings:NotificationEmail"]!,
    $"Order Placed - Order #{order.OrderId}",
    customerEmailBody
);

    if (!string.IsNullOrWhiteSpace(restaurant.Email))
    {
       await _emailService.SendEmailAsync(
    _configuration["EmailSettings:NotificationEmail"]!,
    $"New Order #{order.OrderId}",
    restaurantEmailBody
);
    }
}
catch (Exception)
{
    // Order is already committed, so don't rollback.
}

        return Ok(new
        {
            Success = true,
            Message = "Order placed successfully.",
            OrderId = order.OrderId,
            DeliveryOTP = order.DeliveryOTP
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


// ACTIVE ORDERS

[HttpGet("orders/active")]
public async Task<IActionResult> GetActiveOrders()
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var customer = await _context.Customers
        .FirstOrDefaultAsync(c => c.UserId == userId);

    if (customer == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Customer not found."
        });
    }

    var activeStatuses = new List<string>
    {
        "Placed",
        "Preparing",
        "Assigned",
        "ReadyForPickup",
        "PickedUp",
        "OutForDelivery"
    };

    var orders = await _context.Orders
        .Where(o =>
            o.CustomerId == customer.CustomerId &&
            activeStatuses.Contains(o.OrderStatus))
        .Select(o => new
        {
            o.OrderId,

            Restaurant = _context.Restaurants
                .Where(r => r.RestaurantId == o.RestaurantId)
                .Select(r => r.RestaurantName)
                .FirstOrDefault(),

            o.OrderDate,
            o.OrderStatus,
            o.RestaurantResponse,

            DeliveryPartner = o.DeliveryPartnerId == null
                ? null
                : _context.DeliveryPartners
                    .Where(dp => dp.DeliveryPartnerId == o.DeliveryPartnerId)
                    .Select(dp => new
                    {
                        Name = dp.FirstName + " " + dp.LastName,
                        dp.ContactNumber,
                        dp.VehicleType,
                        dp.VehicleNumber
                    })
                    .FirstOrDefault(),

            Items = _context.OrderItems
                .Where(oi => oi.OrderId == o.OrderId)
                .Join(
                    _context.MenuItems,
                    oi => oi.MenuItemId,
                    mi => mi.MenuItemId,
                    (oi, mi) => new
                    {
                        mi.ItemName,
                        oi.Quantity,
                        oi.UnitPrice,
                        oi.TotalPrice
                    })
                .ToList(),

            PaymentSummary = new
            {
                o.Subtotal,
                Discount = o.DiscountAmount,
                o.DeliveryFee,
                o.PlatformFee,
                o.TipAmount,
                o.TotalAmount
            },

            o.PaymentMethod,
            o.PaymentStatus,
            o.DeliveryAddress,
            o.EstimatedDeliveryTime
        })
        .ToListAsync();

    return Ok(new
    {
        Success = true,
        ActiveOrders = orders
    });
}   

// ORDER HISTORY
[HttpGet("orders/history")]
public async Task<IActionResult> GetOrderHistory()
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var customer = await _context.Customers
        .FirstOrDefaultAsync(c => c.UserId == userId);

    if (customer == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Customer not found."
        });
    }

    var historyStatuses = new List<string>
    {
        "Delivered",
        "Cancelled"
    };

    var orders = await _context.Orders
        .Where(o =>
            o.CustomerId == customer.CustomerId &&
            historyStatuses.Contains(o.OrderStatus))
        .OrderByDescending(o => o.OrderDate)
        .Select(o => new
        {
            o.OrderId,

            Restaurant = _context.Restaurants
                .Where(r => r.RestaurantId == o.RestaurantId)
                .Select(r => r.RestaurantName)
                .FirstOrDefault(),

            o.OrderDate,
            o.OrderStatus,

            DeliveryPartner = o.DeliveryPartnerId == null
                ? null
                : _context.DeliveryPartners
                    .Where(dp => dp.DeliveryPartnerId == o.DeliveryPartnerId)
                    .Select(dp => new
                    {
                        Name = dp.FirstName + " " + dp.LastName,
                        dp.ContactNumber,
                        dp.VehicleType,
                        dp.VehicleNumber
                    })
                    .FirstOrDefault(),

            Items = _context.OrderItems
                .Where(oi => oi.OrderId == o.OrderId)
                .Join(
                    _context.MenuItems,
                    oi => oi.MenuItemId,
                    mi => mi.MenuItemId,
                    (oi, mi) => new
                    {
                        mi.ItemName,
                        oi.OrderItemId,
                        oi.Quantity,
                        oi.UnitPrice,
                        oi.TotalPrice
                        
                    })
                .ToList(),

            PaymentSummary = new
            {
                o.Subtotal,
                Discount = o.DiscountAmount,
                o.DeliveryFee,
                o.PlatformFee,
                o.TipAmount,
                o.TotalAmount
            },

            o.PaymentMethod,
            o.PaymentStatus,
            o.DeliveryAddress,
            o.EstimatedDeliveryTime
        })
        .ToListAsync();

    return Ok(new
    {
        Success = true,
        OrderHistory = orders
    });
}   


// REORDER
[HttpPost("orders/{orderId}/reorder")]
public async Task<IActionResult> Reorder(int orderId)
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var customer = await _context.Customers
        .FirstOrDefaultAsync(c => c.UserId == userId);

    if (customer == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Customer not found."
        });
    }

    // Get the customer's previous order
    var order = await _context.Orders
        .FirstOrDefaultAsync(o =>
            o.OrderId == orderId &&
            o.CustomerId == customer.CustomerId);

    if (order == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Order not found."
        });
    }

    // Reorder only delivered orders
    if (order.OrderStatus != "Delivered")
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Only delivered orders can be reordered."
        });
    }

    // Get previous order items
    var orderItems = await _context.OrderItems
        .Where(oi => oi.OrderId == orderId)
        .ToListAsync();

    if (!orderItems.Any())
    {
        return BadRequest(new
        {
            Success = false,
            Message = "No items found in this order."
        });
    }

    // Check customer's existing cart
    var cart = await _context.Carts
        .FirstOrDefaultAsync(c =>
            c.CustomerId == customer.CustomerId);

    // Existing cart belongs to another restaurant
    if (cart != null && cart.RestaurantId != order.RestaurantId)
    {
        return BadRequest(new
        {
            Success = false,
            ReplaceCart = true,
            Message = "Your cart contains items from another restaurant. Clear your cart before reordering."
        });
    }

    // Create cart if customer doesn't have one
    if (cart == null)
    {
        cart = new Cart
        {
            CustomerId = customer.CustomerId,
            RestaurantId = order.RestaurantId,
            CreatedAt = DateTime.Now
        };

        _context.Carts.Add(cart);
        await _context.SaveChangesAsync();
    }

    int addedItems = 0;
    int unavailableItems = 0;

    foreach (var orderItem in orderItems)
    {
        // Get current menu item
        var menuItem = await _context.MenuItems
            .FirstOrDefaultAsync(m =>
                m.MenuItemId == orderItem.MenuItemId &&
                m.RestaurantId == order.RestaurantId);

        // Item was removed or is unavailable
        if (menuItem == null ||
            menuItem.AvailabilityStatus == "OutOfStock")
        {
            unavailableItems++;
            continue;
        }

        // Check whether item already exists in cart
        var existingCartItem = await _context.CartItems
            .FirstOrDefaultAsync(ci =>
                ci.CartId == cart.CartId &&
                ci.MenuItemId == menuItem.MenuItemId);

        if (existingCartItem != null)
        {
            existingCartItem.Quantity += orderItem.Quantity;

            // Use current menu price
            existingCartItem.UnitPrice = menuItem.Price;

            existingCartItem.TotalPrice =
                existingCartItem.Quantity * menuItem.Price;
        }
        else
        {
            var cartItem = new CartItem
            {
                CartId = cart.CartId,
                MenuItemId = menuItem.MenuItemId,
                Quantity = orderItem.Quantity,

                // Current price, not old order price
                UnitPrice = menuItem.Price,

                TotalPrice = menuItem.Price * orderItem.Quantity
            };

            _context.CartItems.Add(cartItem);
        }

        addedItems++;
    }

    await _context.SaveChangesAsync();

    if (addedItems == 0)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "None of the items from this order are currently available."
        });
    }

    return Ok(new
    {
        Success = true,
        Message = "Items added to cart successfully.",
        AddedItems = addedItems,
        UnavailableItems = unavailableItems,
        CartId = cart.CartId
    });
}

  // Cancel Order
[HttpPut("orders/{id}/cancel")]
public async Task<IActionResult> CancelOrder(int id, CancelOrderRequest request)
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var customer = await _context.Customers
        .FirstOrDefaultAsync(c => c.UserId == userId);

    if (customer == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Customer not found."
        });
    }

    var order = await _context.Orders
        .FirstOrDefaultAsync(o =>
            o.OrderId == id &&
            o.CustomerId == customer.CustomerId);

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

    if (order.RestaurantResponse == "Accepted")
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Order is no longer eligible for cancellation."
        });
    }

    if (request.CancellationReason == CustomerCancellationReason.Other &&
    string.IsNullOrWhiteSpace(request.OtherReason))
{
    return BadRequest(new
    {
        Success = false,
        Message = "Please specify the cancellation reason."
    });
}

    order.OrderStatus = "Cancelled";
    order.CancelledBy = "Customer";
    order.CancellationReason = request.CancellationReason.ToString();

    await _context.SaveChangesAsync();

    return Ok(new
    {
        Success = true,
        Message = "Order cancelled successfully."
    });
}

//Report Order Issue
[HttpPost("orders/{orderId}/issues")]
public async Task<IActionResult> ReportIssue(
    int orderId,
    ReportSupportIssueRequest request)
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var customer = await _context.Customers
        .FirstOrDefaultAsync(c => c.UserId == userId);

    if (customer == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Customer not found."
        });
    }

    var allowedTypes = new[]
    {
        IssueType.OrderNotReceived,
        IssueType.MissingItem,
        IssueType.WrongItem,
        IssueType.FoodQuality,
        IssueType.FoodSafety,
        IssueType.LateDelivery,
        IssueType.PaymentIssue,
        IssueType.RefundIssue,
        IssueType.CouponIssue,
        IssueType.Other
    };

    if (!allowedTypes.Contains(request.IssueType))
    {
        return BadRequest(new
        {
            Success = false,
            Message = "This issue type is not available for customers."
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

    var order = await _context.Orders
        .FirstOrDefaultAsync(o =>
            o.OrderId == orderId &&
            o.CustomerId == customer.CustomerId);

    if (order == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Order not found."
        });
    }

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
        Status = issue.Status.ToString()
    });
}
  
//FEEDBACK
  [HttpPost("feedback")]
public async Task<IActionResult> SubmitFeedback(FeedbackRequest request)
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var customer = await _context.Customers
        .FirstOrDefaultAsync(c => c.UserId == userId);

    if (customer == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Customer not found."
        });
    }

    var order = await _context.Orders
        .FirstOrDefaultAsync(o =>
            o.OrderId == request.OrderId &&
            o.CustomerId == customer.CustomerId);

    if (order == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Order not found."
        });
    }

    if (order.OrderStatus != "Delivered")
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Feedback can only be submitted after delivery."
        });
    }
    if (request.RestaurantRating < 1 || request.RestaurantRating > 5)
{
    return BadRequest(new
    {
        Success = false,
        Message = "Restaurant rating must be between 1 and 5."
    });
}

if (request.DeliveryRating < 1 || request.DeliveryRating > 5)
{
    return BadRequest(new
    {
        Success = false,
        Message = "Delivery rating must be between 1 and 5."
    });
}

    var existingFeedback = await _context.Feedbacks
        .FirstOrDefaultAsync(f => f.OrderId == order.OrderId);

    if (existingFeedback != null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Feedback has already been submitted."
        });
    }

    Feedback feedback = new Feedback
    {
        OrderId = order.OrderId,
        CustomerId = customer.CustomerId,
        RestaurantId = order.RestaurantId,
        DeliveryPartnerId = order.DeliveryPartnerId!.Value,
        RestaurantRating = request.RestaurantRating,
        DeliveryRating = request.DeliveryRating,
        Review = request.Review,
        CreatedAt = DateTime.Now
    };

    _context.Feedbacks.Add(feedback);

    var restaurant = await _context.Restaurants
        .FirstOrDefaultAsync(r => r.RestaurantId == order.RestaurantId);

    if (restaurant != null)
    {
        restaurant.RestaurantRating =
            ((restaurant.RestaurantRating * restaurant.TotalRatings)
            + request.RestaurantRating)
            / (restaurant.TotalRatings + 1);

        restaurant.TotalRatings++;
    }

    var partner = await _context.DeliveryPartners
        .FirstOrDefaultAsync(d =>
            d.DeliveryPartnerId == order.DeliveryPartnerId);

    if (partner != null)
    {
        partner.DeliveryPartnerRating =
            ((partner.DeliveryPartnerRating * partner.TotalRatings)
            + request.DeliveryRating)
            / (partner.TotalRatings + 1);

        partner.TotalRatings++;
    }

    await _context.SaveChangesAsync();

    return Ok(new
    {
        Success = true,
        Message = "Feedback submitted successfully."
    });
}      
        

// Rate Menu Item
[HttpPost("order-items/rating")]
public async Task<IActionResult> RateMenuItem(MenuItemRatingRequest request)
{
    var userId = int.Parse(User.FindFirst("UserId")!.Value);

    var customer = await _context.Customers
        .FirstOrDefaultAsync(c => c.UserId == userId);

    if (customer == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Customer not found."
        });
    }

    if (request.Rating < 1 || request.Rating > 5)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Rating must be between 1 and 5."
        });
    }

    var orderItem = await _context.OrderItems
        .FirstOrDefaultAsync(oi =>
            oi.OrderItemId == request.OrderItemId);

    if (orderItem == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Order item not found."
        });
    }

    var order = await _context.Orders
        .FirstOrDefaultAsync(o =>
            o.OrderId == orderItem.OrderId);

    if (order == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Order not found."
        });
    }

    // Customer can rate only their own order
    if (order.CustomerId != customer.CustomerId)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "You can only rate items from your own orders."
        });
    }

    // Rating allowed only after delivery
    if (order.OrderStatus != "Delivered")
    {
        return BadRequest(new
        {
            Success = false,
            Message = "You can rate the item only after delivery."
        });
    }

    // Prevent duplicate rating
    var existingRating = await _context.MenuItemRatings
        .FirstOrDefaultAsync(r =>
            r.OrderItemId == request.OrderItemId &&
            r.CustomerId == customer.CustomerId);

    if (existingRating != null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "You have already rated this item."
        });
    }

    var rating = new MenuItemRating
    {
        OrderItemId = request.OrderItemId,
        CustomerId = customer.CustomerId,
        Rating = request.Rating,
        CreatedAt = DateTime.Now
    };

    _context.MenuItemRatings.Add(rating);

    await _context.SaveChangesAsync();

    return Ok(new
    {
        Success = true,
        Message = "Menu item rated successfully."
    });
}


//Distance Calculation
        private double CalculateDistance(double lat1,double lon1,double lat2,double lon2)
        {
            const double earthRadius = 6371;

            double dLat = (lat2 - lat1) * Math.PI / 180;
            double dLon = (lon2 - lon1) * Math.PI / 180;

            double a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1 * Math.PI / 180) *
                Math.Cos(lat2 * Math.PI / 180) *
                Math.Sin(dLon / 2) *
                Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return earthRadius * c;
        }

private int CalculateTravelMinutes(Order order, Restaurant restaurant)

{
    
    double distance = CalculateDistance(
        (double)restaurant.Latitude,
        (double)restaurant.Longitude,
        (double)order.Latitude,
        (double)order.Longitude);

    const double averageSpeed = 30.0; // km/hr

    return (int)Math.Ceiling((distance / averageSpeed) * 60);
}
    } 
} 