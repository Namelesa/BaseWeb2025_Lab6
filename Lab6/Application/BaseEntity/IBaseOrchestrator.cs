namespace Lab6.Application.BaseEntity;

public interface IBaseOrchestrator<T> where T : class
{
    Task<OperationResult<T>> AddAsync(T baseEntityDto);
    Task<OperationResult<T>> EditAsync(Guid id, T baseEntityDto);
    Task<OperationResult<string>> DeleteAsync(Guid id);
    Task<OperationResult<T>> GetByIdAsync(Guid id);
}