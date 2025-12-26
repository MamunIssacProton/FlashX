using FlashX.Core.Domain.Campaigns;
using FlashX.Core.Domain.Campaigns.ValueObjects;
using FlashX.Core.Domain.Shops.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashX.Infrastructure.DataAccess.Configurations.Campaigns;

public class CampaignConfiguration : IEntityTypeConfiguration<Campaign>
{
    public void Configure(EntityTypeBuilder<Campaign> builder)
    {
        if (builder == null)
            throw new ArgumentNullException(nameof(builder));

        builder.ToTable("campaign", "campaigns");
        builder.HasKey(x => x.CampaignId);

        builder
            .Property(x => x.CampaignId)
            .HasColumnName("campaignid")
            .HasConversion(v => v.Value, v => new CampaignId(v));

        builder
            .Property(x => x.ShopId)
            .HasColumnName("shopid")
            .HasConversion(x => x.Value, v => new ShopId(v));

        builder
            .Property(x => x.CampaignTitle)
            .HasColumnName("campaigntitle")
            .IsRequired()
            .HasConversion(v => v.Value, v => new CampaignTitle(v));

        builder.Property(x => x.CampaignStartAt).HasColumnName("campaignstartat").IsRequired();
        builder.Property(x => x.CampaignEndAt).HasColumnName("campaignendat");
        builder
            .Property(x => x.CampaignActionType)
            .HasColumnName("campaignactiontype")
            .IsRequired()
            .HasConversion(v => v.ToString(), v => Enum.Parse<CampaignActionType>(v));

        builder
            .Property(x => x.CampaignProgress)
            .HasColumnName("campaignprogress")
            .IsRequired()
            .HasConversion(v => v.ToString(), v => Enum.Parse<CampaignProgress>(v));

        builder
            .Property(x => x.DiscountPercentage)
            .HasColumnName("discountpercentage")
            .IsRequired();
    }
}
