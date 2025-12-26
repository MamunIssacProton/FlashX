using FlashX.Core.Domain.Campaigns;
using FlashX.Core.Domain.Campaigns.ValueObjects;
using MediatR;

namespace FlashX.Worker.Queries.Campaigns.GetCampaigns;

public sealed record GetCampaignsQuery(CampaignId CampaignId) : IRequest<Campaign?>;
