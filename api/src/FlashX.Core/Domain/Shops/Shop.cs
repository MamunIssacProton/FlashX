using FlashX.Core.Domain.Campaigns;
using FlashX.Core.Domain.Products;
using FlashX.Core.Domain.Shops.ValueObjects;

namespace FlashX.Core.Domain.Shops;

public class Shop
{
    public ShopId ShopId { get; }
    public ShopName ShopName { get; }
    public ShopAddress ShopAddress { get; }

    /// <summary>
    /// Child Collections
    /// </summary>
    public List<Product>? Products { get; private set; } = new List<Product>();
    public List<Campaign>? Campaigns { get; private set; } = new List<Campaign>();

    internal Shop(ShopId shopId, ShopName shopName, ShopAddress shopAddress)
    {
        ShopId = shopId;
        ShopName = shopName;
        ShopAddress = shopAddress;
    }

    public static Shop Create(ShopName shopName, ShopAddress shopAddress)
    {
        return new Shop(new ShopId(Guid.NewGuid()), shopName, shopAddress);
    }

    public Shop()
    {
        ShopId = default!;
        ShopName = default!;
        ShopAddress = default!;
    }

    public void AddProducts(IEnumerable<Product> products) => Products?.AddRange(products);

    public void AddProduct(Product product) => Products?.Add(product);

    public void AddCampaign(Campaign campaign) => Campaigns?.Add(campaign);
}
