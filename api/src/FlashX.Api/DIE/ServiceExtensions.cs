using FlashX.Core.Factories;
using FlashX.Core.Services;
using FlashX.Core.Services.MessagingService;
using FlashX.Infrastructure.Commands.Shops.CreateShopCommand;
using FlashX.Infrastructure.DataAccess;
using FlashX.Infrastructure.Factories;
using FlashX.Infrastructure.Services.MessagingService;

namespace FlashX.Api.DIE;

public static class ServiceExtensions
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddMediatR(x =>
        {
            x.RegisterServicesFromAssemblyContaining<CreateShopCommand>();
            x.RegisterServicesFromAssemblyContaining<CreateShopCommandHandler>();
        });
        services.AddScoped<IMessagingService, MessagingService>();
        return services;
    }
}
