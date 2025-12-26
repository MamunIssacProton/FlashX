using FlashX.Core.Domain.Shops;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FlashX.Infrastructure.Queries.Shops.ListShops;

public class ListShopQueryHandler : IRequestHandler<ListShopsQuery, List<Shop>>
{
    private readonly ApplicationDbContext _context;

    public ListShopQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Shop>> Handle(
        ListShopsQuery request,
        CancellationToken cancellationToken
    )
    {
        return await _context.Shops.AsNoTracking().ToListAsync();
    }
}
