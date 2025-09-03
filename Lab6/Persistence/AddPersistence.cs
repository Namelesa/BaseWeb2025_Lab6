using Lab6.Core.Computer;
using Lab6.Core.Employee;
using Lab6.Persistence.Computer;
using Lab6.Persistence.Employee;

namespace Lab6.Persistence;

public static class AddPersistence
{
    public static void AddPersistenceLayer(this IServiceCollection services)
    {
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IComputerRepository, ComputerRepository>();
    }
}