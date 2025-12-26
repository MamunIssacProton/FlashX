using FlashX.Core.Factories;
using FlashX.Core.Options;
using FlashX.Infrastructure.Factories;
using FlashX.Worker;
using FlashX.Worker.DIE;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddPersistence(builder.Configuration);

// Configure RabbitMQ options from appsettings.json with validation
builder
    .Services.AddOptions<RabbitMqOptions>()
    .BindConfiguration(RabbitMqOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

// Register RabbitMQ connection factory
builder.Services.AddSingleton<IRabbitConnectionFactory, RabbitConnectionFactory>();

// Register the campaign processor worker
builder.Services.AddHostedService<CampaignProcessorWorker>();

var host = builder.Build();
host.Run();
