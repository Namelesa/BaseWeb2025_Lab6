using FluentValidation;
using Lab6.Application.Computer;
using Lab6.Application.Computer.Dto;
using Lab6.Application.Computer.Validator;
using Lab6.Application.Employee;
using Lab6.Application.Employee.Dto;
using Lab6.Application.Employee.Validator;
using Microsoft.EntityFrameworkCore;

namespace Lab6.Application;

public static class AddApplication
{
    public static void AddApplicationLayer(this IServiceCollection services)
    {
        services.AddScoped<IValidator<EmployeeDto>, EmployeeValidator>(); 
        services.AddScoped<IValidator<ComputerDto>, ComputerValidator>(); 
        services.AddScoped<IEmployeeOrchestrator, EmployeeOrchestrator>();
        services.AddScoped<IComputerOrchestrator, ComputerOrchestrator>();
    }
}