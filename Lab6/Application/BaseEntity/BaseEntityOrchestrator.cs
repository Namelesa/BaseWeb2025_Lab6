using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using Lab6.Core.BaseEntity;
using KeyNotFoundException = System.Collections.Generic.KeyNotFoundException;

namespace Lab6.Application.BaseEntity;

public abstract class BaseEntityOrchestrator<T, TR>(
    IBaseRepository<TR> baseRepository,
    IValidator<T> validator,
    IMapper mapper
) : IBaseOrchestrator<T>
    where T : class
    where TR : class
{
    public async Task<OperationResult<T>> AddAsync(T dto)
    {
        await ValidateOrThrowAsync(dto);
        var entity = mapper.Map<TR>(dto);
        var result = await baseRepository.AddAsync(entity);
        return OperationResult<T>.Ok(mapper.Map(result, dto));
    }

    public async Task<OperationResult<T>> EditAsync(Guid id, T dto)
    {
        await ValidateOrThrowAsync(dto);
        var entity = await GetEntityOrThrow(id);

        mapper.Map(dto, entity);
        
        await baseRepository.UpdateAsync(entity);
        
        var resultDto = mapper.Map<T>(entity);
        return OperationResult<T>.Ok(resultDto);
    }

    public async Task<OperationResult<string>> DeleteAsync(Guid id)
    {
        var entity = await GetEntityOrThrow(id);
        await baseRepository.DeleteAsync(entity);
        return OperationResult<string>.Ok("Entity deleted successfully");
    }

    public async Task<OperationResult<T>> GetByIdAsync(Guid id)
    {
        var entity = await GetEntityOrThrow(id);
        return OperationResult<T>.Ok(mapper.Map<T>(entity));
    }

    private async Task<TR> GetEntityOrThrow(Guid id)
    {
        var entity = await baseRepository.GetByIdAsync(id);
        if (entity == null)
            throw new KeyNotFoundException($"Entity with id {id} not found.");
        return entity;
    }

    private async Task ValidateOrThrowAsync(T dto)
    {
        ValidationResult validationResult = await validator.ValidateAsync(dto);
        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);
    }
}