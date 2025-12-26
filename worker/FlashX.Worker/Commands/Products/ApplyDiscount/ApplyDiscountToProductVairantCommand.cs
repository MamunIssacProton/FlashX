using FlashX.Core.Domain.Campaigns.ValueObjects;
using FlashX.Core.Domain.Products;
using MediatR;

namespace FlashX.Worker.Commands.Products.ApplyDiscount;

public sealed record ApplyDiscountToProductVairantCommand(
    CampaignId CampaignId,
    decimal DiscountPercentage
) : IRequest;
