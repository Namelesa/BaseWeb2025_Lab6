using Lab6.Application.BaseEntity;
using Lab6.Application.Computer.Dto;
using Lab6.Core.Computer;

namespace Lab6.Application.Computer;

public interface IComputerOrchestrator : IBaseOrchestrator<ComputerDto>
{
    Task<OperationResult<List<ComputerDto>>> GetComputersByFilterAsync(ComputerFilter filter);
    Task<OperationResult<ComputerDto>> GetComputersBySerialNumberAsync(string serialNumber);
}