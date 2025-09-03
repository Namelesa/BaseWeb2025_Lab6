using Lab6.WebApi.Computer.Mapping;
using Lab6.WebApi.Employee.Mapping;
using Lab6.WebApi.GraphQL.Computer;
using Lab6.WebApi.GraphQL.Employee;

namespace Lab6.WebApi;

public static class AddWebApi
{
    public static void AddWebApiLayer(this IServiceCollection services)
    {
        services.AddScoped<EmployeeQuery>();
        services.AddScoped<ComputerQuery>();
        services.AddScoped<EmployeeMutation>();
        services.AddScoped<ComputerMutation>();
        
        services
            .AddGraphQLServer()
            .ModifyRequestOptions(opt => opt.IncludeExceptionDetails = true)
            .AddQueryType(d => d.Name("Query"))
            .AddTypeExtension<EmployeeQuery>()
            .AddTypeExtension<ComputerQuery>()
            .AddMutationType(d => d.Name("Mutation"))
            .AddTypeExtension<EmployeeMutation>()
            .AddTypeExtension<ComputerMutation>();
        
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
     
        services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend", policy =>
            {
                policy.WithOrigins("http://localhost:4200")
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });
        
        services.AddAutoMapper(config => config.AddProfile(new EmployeeMapper()));
        services.AddAutoMapper(config => config.AddProfile(new ComputerMapper()));
    }
}