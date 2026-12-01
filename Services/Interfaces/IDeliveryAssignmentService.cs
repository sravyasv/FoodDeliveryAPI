using FoodDeliveryAPI.Models;

namespace FoodDeliveryAPI.Services.Interfaces
{
    public interface IDeliveryAssignmentService
    {
       Task<DeliveryPartner?> FindNextAvailablePartnerAsync(
    int orderId,
    Restaurant restaurant,
    int excludedPartnerId);
    }
}