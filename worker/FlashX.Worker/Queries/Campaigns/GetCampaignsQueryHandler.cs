using FlashX.Core.Domain.Campaigns;
using FlashX.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FlashX.Worker.Queries.Campaigns.GetCampaigns;

public sealed class GetCampaignsQueryHandler : IRequestHandler<GetCampaignsQuery, Campaign?>
{
    private readonly ApplicationDbContext _context;

    public GetCampaignsQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Campaign?> Handle(
        GetCampaignsQuery request,
        CancellationToken cancellationToken
    )
    {
        return await _context
            .Campaigns.Where(x => x.CampaignId == request.CampaignId)
            .FirstOrDefaultAsync();
    }
}
