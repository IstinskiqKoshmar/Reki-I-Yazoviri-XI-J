using Microsoft.EntityFrameworkCore;
using RekiYazoviri.Data;
using RekiYazoviri.Domain.Entities;
using RekiYazoviri.Services.Contracts;

namespace RekiYazoviri.Services;

public class CrudService<T> : ICrudService<T>
    where T : class, IEntity
{
    private readonly WaterObjectsDbContext context;

    public CrudService(WaterObjectsDbContext context)
    {
        this.context = context;
    }

    public async Task<List<T>> GetAllAsync()
    {
        return await context.Set<T>()
            .AsNoTracking()
            .OrderBy(entity => entity.Id)
            .ToListAsync();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await context.Set<T>()
            .AsNoTracking()
            .FirstOrDefaultAsync(entity => entity.Id == id);
    }

    public async Task<T> CreateAsync(T entity)
    {
        context.Set<T>().Add(entity);
        await context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(T entity)
    {
        var exists = await context.Set<T>().AnyAsync(item => item.Id == entity.Id);
        if (!exists)
        {
            return false;
        }

        context.Set<T>().Update(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await context.Set<T>().FirstOrDefaultAsync(item => item.Id == id);
        if (entity is null)
        {
            return false;
        }

        context.Set<T>().Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }
}
