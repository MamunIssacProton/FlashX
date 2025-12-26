using FlashX.Core.Domain.Products;
using FlashX.Core.Domain.Shops.ValueObjects;
using MediatR;

namespace FlashX.Infrastructure.Queries.Products.ListShopProducts;

public sealed record ListShopProductsQuery(ShopId ShopId) : IRequest<List<Product>>;
