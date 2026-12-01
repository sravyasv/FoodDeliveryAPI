using FoodDeliveryAPI.Data;
using FoodDeliveryAPI.DTOs;
using FoodDeliveryAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodDeliveryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "RestaurantOwner")]
    public class RestaurantsController : ControllerBase
    {
        private readonly FoodDeliveryDbContext _context;

        public RestaurantsController(FoodDeliveryDbContext context)
        {
            _context = context;
        }

        // Register Restaurant
        [HttpPost]
        public async Task<IActionResult> CreateRestaurant(RestaurantCreateRequest request)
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

            var existingRestaurant = await _context.Restaurants
                .FirstOrDefaultAsync(r =>
                    r.RestaurantOwnerId == owner.RestaurantOwnerId &&
                    r.RestaurantName == request.RestaurantName);

            if (existingRestaurant != null)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "A restaurant with this name already exists."
                });
            }

            Restaurant restaurant = new Restaurant
            {
                RestaurantOwnerId = owner.RestaurantOwnerId,
                RestaurantName = request.RestaurantName,
                Email = request.Email,
                ContactNumber = request.ContactNumber,
                Location = request.Location,
                City = request.City,
                Pincode = request.Pincode,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                PreparationTime = request.PreparationTime,
                OpeningTime = request.OpeningTime,
                ClosingTime = request.ClosingTime,
                ApprovalStatus = "Pending",
                IsActive = false,
                RestaurantRating = 0,
                TotalRatings = 0,
                CreatedAt = DateTime.Now
            };

            _context.Restaurants.Add(restaurant);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Success = true,
                Message = "Restaurant submitted successfully. Awaiting admin approval."
            });
        }

        // View My Restaurants
        [HttpGet("my")]
        public async Task<IActionResult> GetMyRestaurants()
        {
            var userId = int.Parse(User.FindFirst("UserId")!.Value);

            var owner = await _context.RestaurantOwners
                .FirstOrDefaultAsync(r => r.UserId == userId);

            if (owner == null)
            {
                return NotFound(new
                {
                    Success = false,
                    Message = "Restaurant owner not found."
                });
            }

            var restaurants = await _context.Restaurants
                .Where(r => r.RestaurantOwnerId == owner.RestaurantOwnerId)
                .Select(r => new
                {
                    r.RestaurantId,
                    r.RestaurantName,
                    r.Email,
                    r.ContactNumber,
                    r.City,
                    r.ApprovalStatus,
                    r.IsActive,
                    r.RestaurantRating,
                    r.TotalRatings,
                    r.CreatedAt
                })
                .ToListAsync();

            return Ok(restaurants);
        }

        // Add Cuisine
        [HttpPost("cuisine")]
        public async Task<IActionResult> AddCuisine(CuisineCreateRequest request)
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
                    r.RestaurantId == request.RestaurantId &&
                    r.RestaurantOwnerId == owner.RestaurantOwnerId);

            if (restaurant == null)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Restaurant not found."
                });
            }

            var existingCuisine = await _context.Cuisines
                .FirstOrDefaultAsync(c =>
                    c.RestaurantId == request.RestaurantId &&
                    c.CuisineName == request.CuisineName);

            if (existingCuisine != null)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Cuisine already exists."
                });
            }

            Cuisine cuisine = new Cuisine
            {
                RestaurantId = request.RestaurantId,
                CuisineName = request.CuisineName
            };

            _context.Cuisines.Add(cuisine);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Success = true,
                Message = "Cuisine added successfully."
            });
        }

        // Add Menu Item
        [HttpPost("menuitem")]
        public async Task<IActionResult> AddMenuItem(MenuItemCreateRequest request)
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
                    r.RestaurantId == request.RestaurantId &&
                    r.RestaurantOwnerId == owner.RestaurantOwnerId);

            if (restaurant == null)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Restaurant not found."
                });
            }

            var cuisine = await _context.Cuisines
                .FirstOrDefaultAsync(c =>
                    c.CuisineId == request.CuisineId &&
                    c.RestaurantId == request.RestaurantId);

            if (cuisine == null)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Cuisine not found."
                });
            }

            var existingItem = await _context.MenuItems
                .FirstOrDefaultAsync(m =>
                    m.RestaurantId == request.RestaurantId &&
                    m.CuisineId == request.CuisineId &&
                    m.ItemName == request.ItemName);

            if (existingItem != null)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Menu item already exists."
                });
            }

            MenuItem menuItem = new MenuItem
            {
                RestaurantId = request.RestaurantId,
                CuisineId = request.CuisineId,
                ItemName = request.ItemName,
                Description = request.Description,
                Price = request.Price,
                IsVegetarian = request.IsVegetarian,
                AvailabilityStatus = request.AvailabilityStatus,
                ImageUrl = request.ImageUrl
            };

            _context.MenuItems.Add(menuItem);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Success = true,
                Message = "Menu item added successfully."
            });
        }

   //OUT OF STOCK
        [HttpPut("menuitem/{id}/out-of-stock")]
        public async Task<IActionResult> MarkItemOutOfStock(int id)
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

    var menuItem = await _context.MenuItems
        .FirstOrDefaultAsync(m => m.MenuItemId == id);

    if (menuItem == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Menu item not found."
        });
    }

    var restaurant = await _context.Restaurants
        .FirstOrDefaultAsync(r =>
            r.RestaurantId == menuItem.RestaurantId &&
            r.RestaurantOwnerId == owner.RestaurantOwnerId);

    if (restaurant == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "You are not authorized to manage this menu item."
        });
    }

    if (menuItem.AvailabilityStatus == "OutOfStock")
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Menu item is already out of stock."
        });
    }

    menuItem.AvailabilityStatus = "OutOfStock";

    await _context.SaveChangesAsync();

    return Ok(new
    {
        Success = true,
        Message = "Menu item marked as out of stock."
    });
}


   //AVAILABLE
        [HttpPut("menuitem/{id}/available")]
        public async Task<IActionResult> MarkItemAvailable(int id)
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

    var menuItem = await _context.MenuItems
        .FirstOrDefaultAsync(m => m.MenuItemId == id);

    if (menuItem == null)
    {
        return NotFound(new
        {
            Success = false,
            Message = "Menu item not found."
        });
    }

    var restaurant = await _context.Restaurants
        .FirstOrDefaultAsync(r =>
            r.RestaurantId == menuItem.RestaurantId &&
            r.RestaurantOwnerId == owner.RestaurantOwnerId);

    if (restaurant == null)
    {
        return BadRequest(new
        {
            Success = false,
            Message = "You are not authorized to manage this menu item."
        });
    }

    if (menuItem.AvailabilityStatus == "Available")
    {
        return BadRequest(new
        {
            Success = false,
            Message = "Menu item is already available."
        });
    }

    menuItem.AvailabilityStatus = "Available";

    await _context.SaveChangesAsync();

    return Ok(new
    {
        Success = true,
        Message = "Menu item is now available."
    });
}
    }
}