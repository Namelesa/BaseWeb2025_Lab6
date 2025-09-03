using Lab6.Application.BaseEntity;
using Lab6.Application.Employee.Dto;
using Lab6.Core.Employee;

namespace Lab6.Application.Employee;

public interface IEmployeeOrchestrator : IBaseOrchestrator<EmployeeDto>
{
    Task<OperationResult<List<ShowEmployeeDto>>> GetEmployeesByFilterAsync(EmployeeFilter filter);
    Task<OperationResult<List<ShowEmployeeDto>>> GetEmployeesByLastNameAsync(string lastName);
}