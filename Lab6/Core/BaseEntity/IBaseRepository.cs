namespace Lab6.Core.BaseEntity;

public interface IBaseRepository<T>
{
    Task<T?> GetByIdAsync(Guid id);
    Task<T> AddAsync(T baseEntity);
    Task<T> UpdateAsync(T baseEntity);
    Task<string> DeleteAsync(T baseEntity);
}