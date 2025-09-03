using Lab6.Core.BaseEntity;
using Microsoft.EntityFrameworkCore;

namespace Lab6.Persistence.BaseEntity;

public abstract class BaseRepository<T>(DbContext db) : IBaseRepository<T> where T : class
{
    public async Task<T?> GetByIdAsync(Guid id) =>
        await db.Set<T>().FindAsync(id);
    public async Task<T> AddAsync(T baseEntity)
    {
        var entity = (await db.Set<T>().AddAsync(baseEntity)).Entity;
        await db.SaveChangesAsync();
        return entity;
    }
    public async Task<T> UpdateAsync(T baseEntity)
    {
        var entity = db.Set<T>().Update(baseEntity).Entity;
        await db.SaveChangesAsync();
        return entity;
    }
    public async Task<string> DeleteAsync(T baseEntity)
    {
        db.Set<T>().Remove(baseEntity);
        await db.SaveChangesAsync();
        return baseEntity.ToString() ?? string.Empty;
    }
}