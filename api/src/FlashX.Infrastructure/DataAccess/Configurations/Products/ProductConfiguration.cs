using FlashX.Core.Domain.Products;
using FlashX.Core.Domain.Products.ValueObjects;
using FlashX.Core.Domain.Shops.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashX.Infrastructure.DataAccess.Configurations.Products;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        if (builder == null)
            throw new ArgumentNullException(nameof(builder));
        builder.ToTable("product", "products");
        builder.HasKey(x => x.ProductId);

        builder
            .Property(x => x.ProductId)
            .HasColumnName("productid")
            .HasConversion(v => v.Value, v => new ProductId(v));

        builder
            .Property(x => x.ShopId)
            .HasColumnName("shopid")
            .HasConversion(v => v.Value, v => new ShopId(v));

        builder
            .Property(x => x.Name)
            .HasColumnName("name")
            .IsRequired()
            .HasConversion(v => v.Value, v => new ProductName(v));

        builder
            .Property(x => x.Description)
            .HasColumnName("description")
            .IsRequired()
            .HasConversion(v => v.Value, v => new ProductDescription(v));

        builder
            .Property(x => x.Price)
            .HasColumnName("price")
            .IsRequired()
            .HasConversion(v => v.Value, v => new ProductPrice(v));

        builder.Property(x => x.Quantity).HasColumnName("quantity").IsRequired();

        builder
            .HasMany(x => x.Variants)
            .WithOne(x => x.Product)
            .HasForeignKey(x => x.ProductId)
            .IsRequired();
    }
}
