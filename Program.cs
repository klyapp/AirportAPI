using AirportAPI.Data;
using AirportAPI.Repositories.Implementations;
using AirportAPI.Repositories.Interfaces;
using AirportAPI.Services.Implementations;
using AirportAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using AirportAPI.Mappings;
using FluentValidation;
using FluentValidation.AspNetCore;
using AirportAPI.Validators;
using AirportAPI.Middleware;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();

builder.Logging.AddConsole();

builder.Logging.AddDebug();

builder.Services.AddControllers();

builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddValidatorsFromAssemblyContaining<CreateAirportDtoValidator>();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Airport API",
        Description = "REST API для управления аэропортами.",
        Contact = new OpenApiContact
        {
            Name = "Егор Кляпышев",
            Email = "egor.2512@mail.ru"
        }
    });
});

builder.Services.AddDbContext<AirportDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IAirportRepository, AirportRepository>();
builder.Services.AddScoped<IAirportService, AirportService>();
builder.Services.AddAutoMapper(cfg =>
{
}, typeof(AirportProfile));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AirportDbContext>();

    await context.Database.MigrateAsync();

    await DatabaseSeeder.SeedAsync(context);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Airport API v1");
        options.RoutePrefix = string.Empty;
    });
}

app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();