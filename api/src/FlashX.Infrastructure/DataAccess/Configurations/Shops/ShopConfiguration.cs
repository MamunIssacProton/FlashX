using FlashX.Core.Domain.Shops;
using FlashX.Core.Domain.Shops.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashX.Infrastructure.DataAccess.Configurations.Shops;

public class ShopConfiguration : IEntityTypeConfiguration<Shop>
{
    public void Configure(EntityTypeBuilder<Shop> builder)
    {
        if (builder == null)
            throw new ArgumentNullException(nameof(builder));

        builder.ToTable("shop", "shops");
        builder.HasKey(x => x.ShopId);

        builder
            .Property(x => x.ShopId)
            .HasColumnName("shopid")
            .HasConversion(v => v.Value, v => new ShopId(v));

        builder
            .Property(x => x.ShopName)
            .HasColumnName("shopname")
            .IsRequired()
            .HasConversion(v => v.Value, v => new ShopName(v));

        builder
            .Property(x => x.ShopAddress)
            .HasColumnName("shopaddress")
            .IsRequired()
            .HasConversion(v => v.Value, v => new ShopAddress(v));

        builder.HasMany(x => x.Products).WithOne(x => x.Shop).HasForeignKey(x => x.ShopId);

        builder.HasMany(x => x.Campaigns).WithOne(x => x.Shop).HasForeignKey(x => x.ShopId);
    }
}
