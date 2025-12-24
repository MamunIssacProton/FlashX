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
    public ProductPrice Price { get; private set; }
    public List<ProductVariant> Variants { get; private set; } = new List<ProductVariant>();
    public int Quantity { get; private set; }
    public Shop Shop { get; }

    internal Product(
        ProductId productId,
        ShopId shopId,
        ProductName name,
        ProductDescription description,
        ProductPrice price,
        int quantity
    )
    {
        ProductId = productId;
        ShopId = shopId;
        Name = name;
        Description = description;
        Price = price;
        Quantity = quantity;
        Shop = default!;
    }

    public Product()
    {
        ProductId = default!;
        ShopId = default!;
        Shop = default!;
        Name = default!;
        Description = default!;
        Price = default!;
        Variants = default!;
        Quantity = default!;
    }

    public static Product Create(
        ShopId shopId,
        ProductName name,
        ProductDescription description,
        ProductPrice price,
        int quantity
    )
    {
        return new Product(
            new ProductId(Guid.NewGuid()),
            shopId,
            name,
            description,
            price,
            quantity
        );
    }

    public void AddVariant(VariantId variantId, string variantName)
    {
        var variant = ProductVariant.Create(variantId, ProductId, variantName);
        Variants.Add(variant);
    }

    public void AddBulkVariants(IEnumerable<ProductVariant> variants) =>
        Variants.AddRange(variants);

    public void SetProductQuantity(int quantity) => Quantity = quantity;

    public void SetProductPrice(ProductPrice price) => Price = price;
}
