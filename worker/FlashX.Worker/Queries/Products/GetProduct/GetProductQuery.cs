using FlashX.Core.Domain.Products;
using FlashX.Core.Domain.Products.ValueObjects;
using MediatR;

namespace FlashX.Worker.Queries.Products.GetProduct;

public sealed record GetProductQuery(ProductId ProductId) : IRequest<Product?>;
