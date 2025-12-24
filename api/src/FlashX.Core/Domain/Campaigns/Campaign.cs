using FlashX.Core.Domain.Campaigns.ValueObjects;
using FlashX.Core.Domain.Shops;
using FlashX.Core.Domain.Shops.ValueObjects;

namespace FlashX.Core.Domain.Campaigns;

public class Campaign
{
    public CampaignId CampaignId { get; }
    public ShopId ShopId { get; }
    public CampaignTitle CampaignTitle { get; }
    public DateTime CampaignStartAt { get; }
    public DateTime? CampaignEndAt { get; }
    public CampaignActionType CampaignActionType { get; }
    public CampaignProgress CampaignProgress { get; private set; }
    public decimal DiscountPercentage { get; }

    // Navigation properties
    public Shop Shop { get; }

    public Campaign(
        CampaignId campaignId,
        ShopId shopId,
        CampaignTitle campaignTitle,
        DateTime campaignStartAt,
        CampaignActionType campaignActionType,
        decimal discountPercentage,
        DateTime? campaignEndAt = null
    )
    {
        CampaignId = campaignId;
        ShopId = shopId;
        CampaignTitle = campaignTitle;
        CampaignStartAt = campaignStartAt;
        CampaignEndAt = campaignEndAt;
        CampaignActionType = campaignActionType;
        CampaignProgress = CampaignProgress.Pending;
        DiscountPercentage = discountPercentage;
        Shop = default!;
    }

    /// <summary>
    /// For EF Core
    /// </summary>
    public Campaign()
    {
        CampaignId = default!;
        ShopId = default!;
        CampaignTitle = default!;
        CampaignStartAt = default!;
        CampaignActionType = default!;
        CampaignProgress = default!;
        DiscountPercentage = default!;
        Shop = default!;
    }

    public void SetProgress(CampaignProgress progress) => CampaignProgress = progress;
}
