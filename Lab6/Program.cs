using Lab6.Application;
using Lab6.Infrastructure;
using Lab6.Infrastructure.Initializer;
using Lab6.Persistence;
using Lab6.WebApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructureLayer(builder.Configuration);
builder.Services.AddPersistenceLayer();
builder.Services.AddApplicationLayer();
builder.Services.AddWebApiLayer();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var dbInitializer = scope.ServiceProvider.GetRequiredService<IDbInitializer>();
    await dbInitializer.Initialize();
}

app.UseCors("AllowFrontend");

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.MapGraphQL();

app.Run();