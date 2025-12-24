using MediatR;

namespace FlashX.Infrastructure.Commands.Shops.CreateShopCommand;

public sealed record CreateShopCommand(int bulkSize) : IRequest;
