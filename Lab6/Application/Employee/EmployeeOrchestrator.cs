using AutoMapper;
using FluentValidation;
using Lab6.Application.BaseEntity;
using Lab6.Application.Employee.Dto;
using Lab6.Core.Employee;

namespace Lab6.Application.Employee;

public class EmployeeOrchestrator(
    IEmployeeRepository employeeRepository,
    IValidator<EmployeeDto> validator,
    IMapper mapper
    ) : BaseEntityOrchestrator<EmployeeDto, EmployeeModel>(employeeRepository, validator, mapper), IEmployeeOrchestrator
{
    public async Task<OperationResult<List<ShowEmployeeDto>>> GetEmployeesByFilterAsync(EmployeeFilter filter)
    {
        var employees = await employeeRepository.GetAllByFilterAsync(filter);
        var list = mapper.Map<List<ShowEmployeeDto>>(employees);
        return OperationResult<List<ShowEmployeeDto>>.Ok(list);
    }
    public async Task<OperationResult<List<ShowEmployeeDto>>> GetEmployeesByLastNameAsync(string lastName)
    {
        var employees = await employeeRepository.GetByLastNameAsync(lastName);
        if (employees == null || !employees.Any())
            return OperationResult<List<ShowEmployeeDto>>.Fail("No employees found with the given last name");
        
        var employeeDtos = mapper.Map<List<ShowEmployeeDto>>(employees);
        return OperationResult<List<ShowEmployeeDto>>.Ok(employeeDtos);
    }
}