using FlashX.Core.Domain.Products;
using FlashX.Core.Domain.Products.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashX.Infrastructure.DataAccess.Configurations.Products;

public class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        if (builder == null)
            throw new ArgumentNullException(nameof(builder));

        builder.ToTable("productvariant", "products");

        builder.HasKey(x => x.VariantId);

        builder
            .Property(x => x.VariantId)
            .HasColumnName("variantid")
            .HasConversion(v => v.Value, v => new VariantId(v));

        builder
            .Property(x => x.ProductId)
            .HasColumnName("productid")
            .HasConversion(v => v.Value, v => new ProductId(v));

        builder.Property(x => x.Name).HasColumnName("name").IsRequired();
        builder.Property(x => x.Price).HasColumnName("price").IsRequired();

        builder.Property(x => x.Quantity).HasColumnName("quantity").IsRequired();
    }
}
