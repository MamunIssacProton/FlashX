using FlashX.Core.Domain.Campaigns;
using FlashX.Core.Domain.Campaigns.ValueObjects;
using FlashX.Core.Services;
using FlashX.Core.Services.MessagingService;
using MediatR;

namespace FlashX.Infrastructure.Commands.Campaigns.AddCampaign;

public class AddCampaignCommandHandler : IRequestHandler<AddCampaignCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMessagingService _messagingService;

    public AddCampaignCommandHandler(IUnitOfWork unitOfWork, IMessagingService messagingService)
    {
        _unitOfWork = unitOfWork;
        _messagingService = messagingService;
    }

    public async Task Handle(AddCampaignCommand request, CancellationToken cancellationToken)
    {
        var campaign = new Campaign(
            new CampaignId(Guid.NewGuid()),
            request.Shop.ShopId,
            request.CampaignTitle,
            request.CampaignStartAt,
            request.CampaignActionType,
            request.DiscountPercentage,
            request.CampaignEndAt
        );
        request.Shop.AddCampaign(campaign);
        await _unitOfWork.Save();
        await _messagingService.PublishCampaignAsync(
            campaign.CampaignId,
            request.CampaignStartAt,
            "campaign.process.queue"
        );
    }
}
