using FlashX.Core.Services;
using FlashX.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FlashX.Worker.Commands.Products.ApplyDiscount;

public class ApplyDiscountToProductVairantCommandHandler
    : IRequestHandler<ApplyDiscountToProductVairantCommand>
{
    private readonly ApplicationDbContext _applicationDbContext;

    public ApplyDiscountToProductVairantCommandHandler(ApplicationDbContext applicationDbContext)
    {
        _applicationDbContext = applicationDbContext;
    }

    public async Task Handle(
        ApplyDiscountToProductVairantCommand request,
        CancellationToken cancellationToken
    )
    {
        await _applicationDbContext
            .ProductVariants.Where(x =>
                x.Product.Shop.Campaigns!.Any(c => c.CampaignId == request.CampaignId)
            )
            .ExecuteUpdateAsync(setters =>
                setters.SetProperty(
                    v => v.Price,
                    v => v.Price - (v.Price * request.DiscountPercentage / 100)
                )
            );

        await _applicationDbContext.SaveChangesAsync();

        Console.WriteLine($"====== Applied discount to variants ====== ");
    }
}
