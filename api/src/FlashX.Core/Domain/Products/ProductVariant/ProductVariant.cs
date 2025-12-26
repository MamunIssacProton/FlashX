using FlashX.Core.Domain.Products.ValueObjects;

namespace FlashX.Core.Domain.Products;

public class ProductVariant
{
    public VariantId VariantId { get; }
    public ProductId ProductId { get; }
    public decimal Price { get; private set; }
    public string Name { get; }

    /// <summary>
    /// Navigation property
    /// </summary>
    public Product Product { get; }
    public int Quantity { get; private set; }

    internal ProductVariant(
        VariantId variantId,
        ProductId productId,
        string name,
        decimal price,
        int quantity
    )
    {
        VariantId = variantId;
        ProductId = productId;
        Name = name;
        Price = price;
        Quantity = quantity;
        Product = default!;
    }

    public static ProductVariant Create(
        VariantId variantId,
        ProductId productId,
        string name,
        decimal price,
        int quantity
    )
    {
        return new ProductVariant(variantId, productId, name, price, quantity);
    }

    /// <summary>
    /// For EFCore
    /// </summary>
    public ProductVariant()
    {
        VariantId = default!;
        ProductId = default!;
        Name = default!;
        Price = default!;
        Quantity = default!;
        Product = default!;
    }

    public void SetQuantity(int quantity) => Quantity = quantity;

    public void SetPrice(decimal price) => Price = price;

    public void ApplyDiscount(decimal discountPercentage)
    {
        var discountAmount = Price * (discountPercentage / 100m);
        var discountedPrice = Price - discountAmount;
        SetPrice(discountedPrice);
    }

    public void RevertDiscount(decimal lastDiscountedPercentage)
    {
        var discountAmount = Price * (lastDiscountedPercentage / 100m);
        var originalPrice = Price + discountAmount;
        SetPrice(originalPrice);
    }
}
