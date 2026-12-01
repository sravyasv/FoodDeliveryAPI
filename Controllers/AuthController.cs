using FoodDeliveryAPI.Data;
using FoodDeliveryAPI.DTOs;
using FoodDeliveryAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace FoodDeliveryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly FoodDeliveryDbContext _context;
        private readonly JwtService _jwtService;

        public AuthController(FoodDeliveryDbContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

[HttpPost("login")]
public async Task<IActionResult> Login(LoginRequest request)
{
    var user = await _context.Users
        .FirstOrDefaultAsync(u => u.Email == request.Email);

    if (user == null)
    {
        return Unauthorized(new
        {
            Success = false,
            Message = "Invalid email or password."
        });
    }
    if (!user.IsActive)
{
    return Unauthorized(new
    {
        Success = false,
        Message = "Your account has been suspended. Please contact the administrator."
    });
}

    bool isPasswordValid = BCrypt.Net.BCrypt.Verify(
        request.Password,
        user.PasswordHash);

    if (!isPasswordValid)
    {
        return Unauthorized(new
        {
            Success = false,
            Message = "Invalid email or password."
        });
    }

    var token = _jwtService.GenerateToken(user);

    return Ok(new
    {
        Success = true,
        Message = "Login successful.",
        Token = token,
        User = new
        {
            user.UserId,
            user.Email,
            user.Role
        }
    });
}
    }
}