using FlashX.Core.Domain.Shops;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FlashX.Infrastructure.Queries.Shops.GetShop;

public class GetShopQueryHandler : IRequestHandler<GetShopQuery, Shop?>
{
    private readonly ApplicationDbContext _context;

    public GetShopQueryHandler(ApplicationDbContext context) => _context = context;

    public async Task<Shop?> Handle(GetShopQuery request, CancellationToken cancellationToken)
    {
        return await _context.Shops.SingleOrDefaultAsync(x => x.ShopId == request.ShopId);
    }
}
