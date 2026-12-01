using Microsoft.EntityFrameworkCore;
using FoodDeliveryAPI.Data;
using FoodDeliveryAPI.Models;
using FoodDeliveryAPI.Services.Interfaces;

namespace FoodDeliveryAPI.Services
{
    public class DeliveryAssignmentTimeoutService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public DeliveryAssignmentTimeoutService(
            IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();

                    var context = scope.ServiceProvider
                        .GetRequiredService<FoodDeliveryDbContext>();

                    var deliveryAssignmentService =
                        scope.ServiceProvider
                            .GetRequiredService<IDeliveryAssignmentService>();

                    var notificationService =
                        scope.ServiceProvider
                            .GetRequiredService<NotificationService>();

                    var expiredAssignments =
                        await context.DeliveryAssignments
                            .Where(a =>
                                a.AssignmentStatus == "Assigned" &&
                                a.ResponseDeadline != null &&
                                a.ResponseDeadline <= DateTime.Now)
                            .ToListAsync(stoppingToken);

                    foreach (var assignment in expiredAssignments)
                    {
                        assignment.AssignmentStatus = "Expired";
                        assignment.RespondedAt = DateTime.Now;

                        var partner = await context.DeliveryPartners
                            .FirstOrDefaultAsync(
                                p => p.DeliveryPartnerId ==
                                     assignment.DeliveryPartnerId,
                                stoppingToken);

                        if (partner != null)
                        {
                            partner.AvailabilityStatus = "Available";
                        }

                        await context.SaveChangesAsync(stoppingToken);

                        await ReassignOrder(
                            context,
                            deliveryAssignmentService,
                            notificationService,
                            assignment.OrderId,
                            assignment.DeliveryPartnerId,
                            stoppingToken);
                    }

                    await Task.Delay(
                        TimeSpan.FromMinutes(1),
                        stoppingToken);
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        $"Delivery assignment timeout error: {ex}");

                    await Task.Delay(
                        TimeSpan.FromMinutes(1),
                        stoppingToken);
                }
            }
        }

        private async Task ReassignOrder(
            FoodDeliveryDbContext context,
            IDeliveryAssignmentService deliveryAssignmentService,
            NotificationService notificationService,
            int orderId,
            int expiredPartnerId,
            CancellationToken stoppingToken)
        {
            var order = await context.Orders
                .FirstOrDefaultAsync(
                    o => o.OrderId == orderId,
                    stoppingToken);

            if (order == null)
                return;

            var restaurant = await context.Restaurants
                .FirstOrDefaultAsync(
                    r => r.RestaurantId == order.RestaurantId,
                    stoppingToken);

            if (restaurant == null)
                return;

            var settings = await context.PlatformSettings
                .FirstOrDefaultAsync(stoppingToken);

            if (settings == null)
                return;

            var nextPartner =
                await deliveryAssignmentService
                    .FindNextAvailablePartnerAsync(
                        order.OrderId,
                        restaurant,
                        expiredPartnerId);

            if (nextPartner == null)
                return;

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

            context.DeliveryAssignments.Add(newAssignment);

            await context.SaveChangesAsync(stoppingToken);

            notificationService.SendNotification(
                nextPartner.FirstName + " " +
                nextPartner.LastName,
                $"A delivery request has been assigned to you.\n" +
                $"Order ID : {order.OrderId}\n" +
                $"Restaurant : {restaurant.RestaurantName}\n" +
                $"Please accept or reject the request.");
        }
    }
}