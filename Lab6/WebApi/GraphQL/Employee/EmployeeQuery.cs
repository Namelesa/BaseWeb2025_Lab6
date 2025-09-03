using Lab6.Application.Employee;
using Lab6.Application.Employee.Dto;
using Lab6.Core.Employee;

namespace Lab6.WebApi.GraphQL.Employee;

[ExtendObjectType("Query")]
public class EmployeeQuery(IEmployeeOrchestrator employeeOrchestrator)
{
    public async Task<List<ShowEmployeeDto>> GetEmployees(string? lastName, string? roomNumber, string? departmentName)
    {
        var result = string.IsNullOrEmpty(lastName) 
            ? await employeeOrchestrator.GetEmployeesByFilterAsync(new EmployeeFilter(roomNumber, departmentName))
            : await employeeOrchestrator.GetEmployeesByLastNameAsync(lastName);

        return result.Success ? result.Data ?? [] : [];
    }
    public async Task<EmployeeDto?> GetEmployeeById(Guid id)
    {
        var result = await employeeOrchestrator.GetByIdAsync(id);
        return result.Success 
            ? result.Data 
            : null;
    }
}