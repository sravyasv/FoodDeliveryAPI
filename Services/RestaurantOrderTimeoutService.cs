using Microsoft.EntityFrameworkCore;
using FoodDeliveryAPI.Data;

namespace FoodDeliveryAPI.Services
{
    public class RestaurantOrderTimeoutService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public RestaurantOrderTimeoutService(
            IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();

                var context = scope.ServiceProvider
                    .GetRequiredService<FoodDeliveryDbContext>();

                var expiredOrders = await context.Orders
                    .Where(o =>
                        o.RestaurantResponse == "Pending" &&
                        o.OrderStatus == "Placed" &&
                        o.RestaurantResponseDeadline != null &&
                        o.RestaurantResponseDeadline <= DateTime.Now)
                    .ToListAsync(stoppingToken);

                foreach (var order in expiredOrders)
                {
                    order.RestaurantResponse = "Timeout";
                    order.OrderStatus = "Cancelled";
                    order.CancelledBy = "System";
                    order.CancellationReason =
                        "Restaurant did not respond within the allowed time.";
                }

                if (expiredOrders.Any())
                {
                    await context.SaveChangesAsync(stoppingToken);
                }

                await Task.Delay(
                    TimeSpan.FromMinutes(1),
                    stoppingToken);
            }
        }
    }
}