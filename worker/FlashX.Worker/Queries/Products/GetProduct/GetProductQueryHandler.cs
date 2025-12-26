using FlashX.Core.Domain.Products;
using FlashX.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FlashX.Worker.Queries.Products.GetProduct;

public class GetProductQueryHandler : IRequestHandler<GetProductQuery, Product?>
{
    private readonly ApplicationDbContext _context;

    public GetProductQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Product?> Handle(GetProductQuery request, CancellationToken cancellationToken)
    {
        return await _context
            .Products.Where(x => x.ProductId == request.ProductId)
            .FirstOrDefaultAsync();
    }
}
