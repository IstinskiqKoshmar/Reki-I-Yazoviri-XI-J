using RekiYazoviri.Domain.Entities;

namespace RekiYazoviri.Services.Contracts;

public interface ICrudService<T>
    where T : class, IEntity
{
    Task<List<T>> GetAllAsync();

    Task<T?> GetByIdAsync(int id);

    Task<T> CreateAsync(T entity);

    Task<bool> UpdateAsync(T entity);

    Task<bool> DeleteAsync(int id);
}
