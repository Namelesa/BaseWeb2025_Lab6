using System.ComponentModel.DataAnnotations;
using AutoMapper;
using Lab6.Application.Employee;
using Lab6.Application.Employee.Dto;
using Lab6.Core.Employee;
using Lab6.WebApi.Employee.Contract;
using Microsoft.AspNetCore.Mvc;

namespace Lab6.WebApi.Employee;

[ApiController]
[Route("api/[controller]")]
[ResultHandler]
public class EmployeeController(
    IEmployeeOrchestrator employeeOrchestrator,
    IMapper mapper
    ) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetEmployeeById([Required] Guid id) => 
        Ok(new {message = await employeeOrchestrator.GetByIdAsync(id)});

    [HttpGet("filter")]
    public async Task<IActionResult> GetEmployeesByFilter([Required, FromQuery] EmployeeFilter filter) =>
        Ok(await employeeOrchestrator.GetEmployeesByFilterAsync(filter));

    [HttpGet("lastname/{lastName}")]
    public async Task<IActionResult> GetEmployeesByLastName([FromRoute] string lastName) =>
        Ok(await employeeOrchestrator.GetEmployeesByLastNameAsync(lastName));
    
    [HttpPost("add")]
    public async Task<IActionResult> CreateEmployee([Required, FromBody] EmployeeContract request)=>
        Ok(await employeeOrchestrator.AddAsync(Mapping(request)));
        
    [HttpPut("edit/{id:guid}")]
    public async Task<IActionResult> UpdateEmployee([FromRoute] Guid id, [Required, FromBody] EmployeeContract request) =>
        Ok(await employeeOrchestrator.EditAsync(id, Mapping(request)));

    [HttpDelete("delete/{id:guid}")]
    public async Task<IActionResult> DeleteEmployee([FromRoute] Guid id)
    {
        await employeeOrchestrator.DeleteAsync(id);
        return Ok(new { message = "Employee deleted successfully", id });
    }
    private EmployeeDto Mapping(EmployeeContract request)
    {
        return mapper.Map<EmployeeDto>(request);
    }
}