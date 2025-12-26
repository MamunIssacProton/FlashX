using FlashX.Core.Domain.Campaigns;
using FlashX.Core.Domain.Campaigns.ValueObjects;
using MediatR;

namespace FlashX.Worker.Commands.Campaigns.SetCampaignProgress;

public sealed record SetCampaignProgressCommand(
    Campaign Campaign,
    CampaignProgress CampaignProgress
) : IRequest;
