using FoodDeliveryAPI.Data;
using FoodDeliveryAPI.Models;
using FoodDeliveryAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FoodDeliveryAPI.Services
{
    public class DeliveryAssignmentService : IDeliveryAssignmentService
    {
        private readonly FoodDeliveryDbContext _context;

        public DeliveryAssignmentService(FoodDeliveryDbContext context)
        {
            _context = context;
        }

        public async Task<DeliveryPartner?> FindNextAvailablePartnerAsync(
    int orderId,
    Restaurant restaurant,
    int excludedPartnerId)
        {
            var settings = await _context.PlatformSettings
                .FirstOrDefaultAsync();

            if (settings == null)
            {
                throw new InvalidOperationException(
                    "Platform settings not found.");
            }

            var excludedPartnerIds = await _context.DeliveryAssignments
                .Where(a =>
                    a.OrderId == orderId &&
                    (a.AssignmentStatus == "Rejected" ||
                     a.AssignmentStatus == "CancelledByPartner" || a.AssignmentStatus == "Expired"))
                .Select(a => a.DeliveryPartnerId)
                .ToListAsync();

            double partnerRadius =
                Convert.ToDouble(settings.PartnerAssignmentRadius);

            var availablePartners = await _context.DeliveryPartners
                .Where(p =>
                    p.ApprovalStatus == "Approved" &&
                    p.AvailabilityStatus == "Available" &&
                    !excludedPartnerIds.Contains(p.DeliveryPartnerId) &&
p.DeliveryPartnerId != excludedPartnerId)
                .ToListAsync();

            return availablePartners
                .Select(p => new
                {
                    Partner = p,
                    Distance = CalculateDistance(
                        restaurant.Latitude,
                        restaurant.Longitude,
                        p.Latitude,
                        p.Longitude)
                })
                .Where(x => x.Distance <= partnerRadius)
                .OrderBy(x => x.Distance)
                .Select(x => x.Partner)
                .FirstOrDefault();
        }

        private double CalculateDistance(
            decimal latitude1,
            decimal longitude1,
            decimal latitude2,
            decimal longitude2)
        {
            const double earthRadius = 6371;

            double dLat = ToRadians(
                (double)latitude2 - (double)latitude1);

            double dLon = ToRadians(
                (double)longitude2 - (double)longitude1);

            double lat1 = ToRadians((double)latitude1);
            double lat2 = ToRadians((double)latitude2);

            double a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1) *
                Math.Cos(lat2) *
                Math.Sin(dLon / 2) *
                Math.Sin(dLon / 2);

            double c =
                2 * Math.Atan2(
                    Math.Sqrt(a),
                    Math.Sqrt(1 - a));

            return earthRadius * c;
        }

        private double ToRadians(double value)
        {
            return value * Math.PI / 180;
        }
    }
}