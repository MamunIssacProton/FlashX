using FlashX.Core.Domain.Campaigns;
using FlashX.Core.Domain.Campaigns.ValueObjects;
using FlashX.Core.Services;
using MediatR;

namespace FlashX.Infrastructure.Commands.Campaigns.AddCampaign;

public class AddCampaignCommandHandler : IRequestHandler<AddCampaignCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public AddCampaignCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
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
    }
}
