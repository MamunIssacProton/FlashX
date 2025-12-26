using FlashX.Core.Domain.Products;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FlashX.Infrastructure.Queries.Products.ListShopProducts;

public class ListShopProductsQueryHandler : IRequestHandler<ListShopProductsQuery, List<Product>>
{
    private readonly ApplicationDbContext _context;

    public ListShopProductsQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> Handle(
        ListShopProductsQuery request,
        CancellationToken cancellationToken
    )
    {
        return await _context
            .Products.AsNoTracking()
            .Where(x => x.ShopId == request.ShopId)
            .ToListAsync();
    }
}
