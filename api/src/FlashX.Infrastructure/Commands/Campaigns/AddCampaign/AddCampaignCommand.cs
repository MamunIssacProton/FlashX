using FlashX.Core.Domain.Campaigns.ValueObjects;
using FlashX.Core.Domain.Shops;
using MediatR;

namespace FlashX.Infrastructure.Commands.Campaigns.AddCampaign;

public sealed record AddCampaignCommand(
    Shop Shop,
    CampaignTitle CampaignTitle,
    DateTime CampaignStartAt,
    CampaignActionType CampaignActionType,
    decimal DiscountPercentage,
    DateTime? CampaignEndAt = null
) : IRequest;
