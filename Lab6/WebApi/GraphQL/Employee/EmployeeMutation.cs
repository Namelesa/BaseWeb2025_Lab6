using Lab6.Application.Employee;
using Lab6.Application.Employee.Dto;

namespace Lab6.WebApi.GraphQL.Employee;
[ExtendObjectType("Mutation")]
public class EmployeeMutation(IEmployeeOrchestrator employeeOrchestrator)
{
    public async Task<EmployeeDto> AddEmployee(EmployeeDto dto)
    {
        var result = await employeeOrchestrator.AddAsync(dto);
        return result.Data!;
    }

    public async Task<EmployeeDto> EditEmployee(Guid id, EmployeeDto dto)
    {
        var result = await employeeOrchestrator.EditAsync(id, dto);
        return result.Data!;
    }

    public async Task<string> DeleteEmployee(Guid id)
    {
        var result = await employeeOrchestrator.DeleteAsync(id);
        return result.Data!;
    }
}
