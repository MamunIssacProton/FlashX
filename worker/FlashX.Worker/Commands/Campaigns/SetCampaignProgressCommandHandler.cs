using FlashX.Core.Services;
using MediatR;

namespace FlashX.Worker.Commands.Campaigns.SetCampaignProgress;

public class SetCampaignProgressCommandHandler : IRequestHandler<SetCampaignProgressCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public SetCampaignProgressCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(
        SetCampaignProgressCommand request,
        CancellationToken cancellationToken
    )
    {
        request.Campaign.SetProgress(request.CampaignProgress);
        await _unitOfWork.Save();
    }
}
