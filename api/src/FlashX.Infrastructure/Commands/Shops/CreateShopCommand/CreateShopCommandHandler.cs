using Bogus;
using FlashX.Core.Domain.Shops;
using FlashX.Core.Domain.Shops.ValueObjects;
using FlashX.Core.Services;
using MediatR;

namespace FlashX.Infrastructure.Commands.Shops.CreateShopCommand;

public class CreateShopCommandHandler : IRequestHandler<CreateShopCommand>
{
    private readonly ApplicationDbContext _context;
    private readonly IUnitOfWork _unitOfWork;

    public CreateShopCommandHandler(ApplicationDbContext context, IUnitOfWork unitOfWork)
    {
        _context = context;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(CreateShopCommand request, CancellationToken cancellationToken)
    {
        var shops = GenerateShops(request.bulkSize);

        foreach (var shop in shops)
        {
            _context.Shops.Add(shop);
        }
        await _unitOfWork.Save();
    }

    private List<Shop> GenerateShops(int bulkSize)
    {
        List<Shop> shops = new List<Shop>();
        for (int i = 0; i < bulkSize; i++)
        {
            var shopFaker = new Faker<Shop>().CustomInstantiator(f =>
                Shop.Create(
                    new ShopName(f.Company.CompanyName()),
                    new ShopAddress(f.Address.FullAddress())
                )
            );

            var shop = shopFaker.Generate();
            shops.Add(shop);
        }
        return shops;
    }
}
