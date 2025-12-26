using FlashX.Core.Domain.Shops;
using MediatR;

namespace FlashX.Infrastructure.Queries.Shops.ListShops;

public sealed record ListShopsQuery : IRequest<List<Shop>>;
