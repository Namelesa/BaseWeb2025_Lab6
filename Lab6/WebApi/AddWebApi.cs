using Lab6.WebApi.Computer.Mapping;
using Lab6.WebApi.Employee.Mapping;

namespace Lab6.WebApi;

public static class AddWebApi
{
    public static void AddWebApiLayer(this IServiceCollection services)
    {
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