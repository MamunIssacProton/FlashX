using FlashX.Core.Domain.Shops;
using MediatR;

namespace FlashX.Infrastructure.Commands.Products.AddProduct;

public sealed record AddProductCommand(Shop Shop, int bulkSize) : IRequest;
