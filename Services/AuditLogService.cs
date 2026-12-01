using FoodDeliveryAPI.Data;
using FoodDeliveryAPI.Models;

namespace FoodDeliveryAPI.Services;

public class AuditLogService
{
    private readonly FoodDeliveryDbContext _context;

    public AuditLogService(FoodDeliveryDbContext context)
    {
        _context = context;
    }

    public async Task LogAsync(
        int? userId,
        string action,
        string entityType,
        int? entityId,
        string description)
    {
        var auditLog = new AuditLog
        {
            UserId = userId,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            Description = description,
            CreatedAt = DateTime.Now
        };

        _context.AuditLogs.Add(auditLog);

        await _context.SaveChangesAsync();
    }
}