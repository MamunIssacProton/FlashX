using FlashX.Core.Domain.Products.ValueObjects;
using FlashX.Core.Domain.Shops;
using FlashX.Core.Domain.Shops.ValueObjects;

namespace FlashX.Core.Domain.Products;

public class Product
{
    public ProductId ProductId { get; }
    public ShopId ShopId { get; }
    public ProductName Name { get; }
    public ProductDescription Description { get; }
    public List<ProductVariant> Variants { get; private set; } = new List<ProductVariant>();

    public Shop Shop { get; }

    internal Product(
        ProductId productId,
        ShopId shopId,
        ProductName name,
        ProductDescription description
    )
    {
        ProductId = productId;
        ShopId = shopId;
        Name = name;
        Description = description;
        Shop = default!;
    }

    public Product()
    {
        ProductId = default!;
        ShopId = default!;
        Shop = default!;
        Name = default!;
        Description = default!;
        Variants = default!;
    }

    public static Product Create(ShopId shopId, ProductName name, ProductDescription description)
    {
        return new Product(new ProductId(Guid.NewGuid()), shopId, name, description);
    }

    public void AddVariant(VariantId variantId, string variantName, decimal price, int quantity)
    {
        var variant = ProductVariant.Create(variantId, ProductId, variantName, price, quantity);
        Variants.Add(variant);
    }

    public void AddBulkVariants(IEnumerable<ProductVariant> variants) =>
        Variants.AddRange(variants);
}
