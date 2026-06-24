using Microsoft.EntityFrameworkCore;
using RekiYazoviri.Data;
using RekiYazoviri.Domain.Entities;

namespace RekiYazoviri.Services;

public class ReservoirService : CrudService<Reservoir>
{
    private readonly WaterObjectsDbContext context;

    public ReservoirService(WaterObjectsDbContext context)
        : base(context)
    {
        this.context = context;
    }

    public async Task<List<Reservoir>> GetFishingReservoirsAsync()
    {
        return await context.Reservoirs
            .AsNoTracking()
            .Where(reservoir => reservoir.IsFishingAllowed)
            .OrderBy(reservoir => reservoir.Name)
            .ToListAsync();
    }
}
