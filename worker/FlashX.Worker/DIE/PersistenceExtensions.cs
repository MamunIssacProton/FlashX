using FlashX.Core.Services;
using FlashX.Infrastructure;
using FlashX.Infrastructure.DataAccess;
using FlashX.Worker.Queries.Products.GetProduct;
using Microsoft.EntityFrameworkCore;

namespace FlashX.Worker.DIE;

public static class PersistenceExtensions
{
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("Flashx"),
                o => o.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)
            )
        );
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddMediatR(x =>
        {
            x.RegisterServicesFromAssemblyContaining<GetProductQuery>();
            x.RegisterServicesFromAssemblyContaining<GetProductQueryHandler>();
        });
        return services;
    }
}
