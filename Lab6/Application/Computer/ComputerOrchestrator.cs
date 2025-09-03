using AutoMapper;
using FluentValidation;
using Lab6.Application.BaseEntity;
using Lab6.Application.Computer.Dto;
using Lab6.Core.Computer;

namespace Lab6.Application.Computer;

public class ComputerOrchestrator(
    IComputerRepository computerRepository,
    IValidator<ComputerDto> validator,
    IMapper mapper
    ) :BaseEntityOrchestrator<ComputerDto, ComputerModel>(computerRepository, validator, mapper), IComputerOrchestrator
{
    public async Task<OperationResult<List<ComputerDto>>> GetComputersByFilterAsync(ComputerFilter filter)=>
        OperationResult<List<ComputerDto>>
            .Ok(mapper.Map<List<ComputerDto>>(await computerRepository.GetAllByFilterAsync(filter)));
    public async Task<OperationResult<ComputerDto>> GetComputersBySerialNumberAsync(string serialNumber)
    {
        var computers = await computerRepository.GetBySerialNumberAsync(serialNumber);
        var computerDto = mapper.Map<ComputerDto>(computers);
        return OperationResult<ComputerDto>.Ok(computerDto);
    }
}