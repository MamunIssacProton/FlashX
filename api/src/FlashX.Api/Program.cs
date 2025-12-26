using FlashX.Api.DIE;
using FlashX.Core.Options;

var builder = WebApplication.CreateBuilder(args);

// Configure RabbitMQ options from appsettings.json with validation
builder
    .Services.AddOptions<RabbitMqOptions>()
    .BindConfiguration(RabbitMqOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddMessaging();
builder.Services.AddServices();
builder.Services.AddVersioning();

// Add health checks
builder.Services.AddHealthChecks();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc(
        "v1",
        new Microsoft.OpenApi.Models.OpenApiInfo
        {
            Title = "FlashX API",
            Version = "v1",
            Description = "FlashX API for managing products and orders",
        }
    );
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "FlashX API v1");
        options.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
    });
}

// In production, HTTPS is typically handled by the ingress/load balancer
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.MapControllers();

// Map health check endpoint
app.MapHealthChecks("/health");

app.Run();
