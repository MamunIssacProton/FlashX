using FlashX.Core.Domain.Products.ValueObjects;

namespace FlashX.Core.Domain.Products;

public class ProductVariant
{
    public VariantId VariantId { get; }
    public ProductId ProductId { get; }

    public string Name { get; }

    /// <summary>
    /// Navigation property
    /// </summary>
    public Product Product { get; }

    internal ProductVariant(VariantId variantId, ProductId productId, string name)
    {
        VariantId = variantId;
        ProductId = productId;
        Name = name;
        Product = default!;
    }

    public static ProductVariant Create(VariantId variantId, ProductId productId, string name)
    {
        return new ProductVariant(variantId, productId, name);
    }

    /// <summary>
    /// For EFCore
    /// </summary>
    public ProductVariant()
    {
        VariantId = default!;
        ProductId = default!;
        Name = default!;
        Product = default!;
    }
}
