using Microsoft.EntityFrameworkCore;
using RekiYazoviri.Data;
using RekiYazoviri.Domain.Entities;

namespace RekiYazoviri.Services;

public class RiverService : CrudService<River>
{
    private readonly WaterObjectsDbContext context;

    public RiverService(WaterObjectsDbContext context)
        : base(context)
    {
        this.context = context;
    }

    public async Task<List<River>> SearchByNameAsync(string name)
    {
        return await context.Rivers
            .AsNoTracking()
            .Where(river => river.Name.Contains(name))
            .OrderBy(river => river.Name)
            .ToListAsync();
    }
}
