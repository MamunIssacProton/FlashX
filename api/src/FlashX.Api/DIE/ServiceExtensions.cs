using FlashX.Core.Services;
using FlashX.Infrastructure.Commands.Shops.CreateShopCommand;
using FlashX.Infrastructure.DataAccess;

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
        return services;
    }
}
