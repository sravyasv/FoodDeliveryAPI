using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using FoodDeliveryAPI.Data;

namespace FoodDeliveryAPI.Filters
{
    public class ActiveUserFilter : IAsyncActionFilter
    {
        private readonly FoodDeliveryDbContext _context;

        public ActiveUserFilter(FoodDeliveryDbContext context)
        {
            _context = context;
        }

        public async Task OnActionExecutionAsync(
            ActionExecutingContext context,
            ActionExecutionDelegate next)
        {
            if (context.HttpContext.User.Identity?.IsAuthenticated == true)
            {
                var userIdClaim = context.HttpContext.User.FindFirst("UserId");

                if (userIdClaim != null)
                {
                    int userId = int.Parse(userIdClaim.Value);

                    var user = await _context.Users
                        .FirstOrDefaultAsync(u => u.UserId == userId);

                    if (user == null || !user.IsActive)
                    {
                        context.Result = new UnauthorizedObjectResult(new
                        {
                            Success = false,
                            Message = "Your account has been suspended. Please contact the administrator."
                        });

                        return;
                    }
                }
            }

            await next();
        }
    }
}