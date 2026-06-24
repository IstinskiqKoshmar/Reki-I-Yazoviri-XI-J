using Microsoft.EntityFrameworkCore;
using RekiYazoviri.Data;
using RekiYazoviri.Domain.Entities;

namespace RekiYazoviri.Services;

public class WaterAlertService : CrudService<WaterAlert>
{
    private readonly WaterObjectsDbContext context;

    public WaterAlertService(WaterObjectsDbContext context)
        : base(context)
    {
        this.context = context;
    }

    public async Task<List<WaterAlert>> GetActiveAlertsAsync()
    {
        return await context.WaterAlerts
            .AsNoTracking()
            .Where(alert => alert.IsActive)
            .OrderByDescending(alert => alert.IssuedAt)
            .ToListAsync();
    }
}
