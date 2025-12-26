using System.ComponentModel.DataAnnotations;

namespace FlashX.Core.Options;

/// <summary>
/// RabbitMQ configuration options bound from appsettings.json
/// Shared across Api, Infrastructure, and Worker projects
/// </summary>
public class RabbitMqOptions
{
    public const string SectionName = "RabbitMq";

    [Required(ErrorMessage = "RabbitMq:HostName is required in appsettings.json")]
    public string HostName { get; set; } = null!;

    [Required]
    [Range(1, 65535, ErrorMessage = "RabbitMq:Port must be between 1 and 65535")]
    public int Port { get; set; }

    [Required(ErrorMessage = "RabbitMq:UserName is required in appsettings.json")]
    public string UserName { get; set; } = null!;

    [Required(ErrorMessage = "RabbitMq:Password is required in appsettings.json")]
    public string Password { get; set; } = null!;

    [Required(ErrorMessage = "RabbitMq:VirtualHost is required in appsettings.json")]
    public string VirtualHost { get; set; } = null!;

    [Required(ErrorMessage = "RabbitMq:ExchangeName is required in appsettings.json")]
    public string ExchangeName { get; set; } = null!;

    [Required(ErrorMessage = "RabbitMq:QueueName is required in appsettings.json")]
    public string QueueName { get; set; } = null!;
}
