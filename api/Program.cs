using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyEntityFrameworkScaffoldingDemo;

public class Program
{
    public static void ConfigureServices(IServiceCollection services)
    {
        services.AddOpenApiDocument();
        services.AddScoped<IPetshopService, PetshopService>();
        services.AddProblemDetails();
        services.AddDbContext<MyDbContext>((services,options) =>
        {
            options.UseNpgsql(services.GetRequiredService<IConfiguration>().GetValue<string>("Db"));
        });
        services.AddControllers().AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        });
    }
    
    public static void Main()
    {
        var builder = WebApplication.CreateBuilder();
        ConfigureServices(builder.Services);

        var app = builder.Build();
        app.MapControllers();
        app.UseOpenApi();
        app.UseSwaggerUi();
        app.Run();
    }
}

