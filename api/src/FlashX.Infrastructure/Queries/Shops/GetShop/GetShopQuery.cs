using FlashX.Core.Domain.Shops;
using FlashX.Core.Domain.Shops.ValueObjects;
using MediatR;

namespace FlashX.Infrastructure.Queries.Shops.GetShop;

public sealed record GetShopQuery(ShopId ShopId) : IRequest<Shop?>;
