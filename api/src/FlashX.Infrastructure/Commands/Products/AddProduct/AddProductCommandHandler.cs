using System.Collections.Concurrent;
using Bogus;
using FlashX.Core.Domain.Products;
using FlashX.Core.Domain.Products.ValueObjects;
using FlashX.Core.Domain.Shops.ValueObjects;
using FlashX.Core.Services;
using MediatR;

namespace FlashX.Infrastructure.Commands.Products.AddProduct;

public class AddProductCommandHandler : IRequestHandler<AddProductCommand>
{
    private readonly ApplicationDbContext context;
    private readonly IUnitOfWork unitOfWork;

    public AddProductCommandHandler(ApplicationDbContext _context, IUnitOfWork _unitOfWork)
    {
        context = _context;
        unitOfWork = _unitOfWork;
    }

    public async Task Handle(AddProductCommand request, CancellationToken cancellationToken)
    {
        var products = GenerateProductsForShop(request.Shop.ShopId, request.bulkSize);
        request.Shop.AddProducts(products);
        await unitOfWork.Save();
    }

    private List<Product> GenerateProductsForShop(ShopId shopId, int bulkSize)
    {
        var products = new List<Product>();
        int variantCount = 100_000;
        var parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = -1 }; // use all cores

        for (int i = 0; i < bulkSize; i++)
        {
            // Generate a product
            var product = new Faker<Product>()
                .CustomInstantiator(f =>
                    Product.Create(
                        shopId,
                        new ProductName(f.Commerce.ProductName()),
                        new ProductDescription(f.Commerce.ProductDescription()),
                        new ProductPrice(decimal.Parse(f.Commerce.Price())),
                        f.Random.Int(1, 1_000_000)
                    )
                )
                .Generate();

            // Thread-safe collection to hold generated variants
            var variantsBag = new ConcurrentBag<ProductVariant>();

            // Configure the variant Faker once
            var varientFaker = new Faker<ProductVariant>().CustomInstantiator(f =>
                ProductVariant.Create(
                    new VariantId(Guid.NewGuid()),
                    product.ProductId,
                    f.Commerce.Categories(1).First()
                )
            );

            // Generate variants in parallel
            Parallel.For(
                0,
                variantCount,
                parallelOptions,
                _ =>
                {
                    var variant = varientFaker.Generate();
                    variantsBag.Add(variant);
                }
            );

            // Attach generated variants to product
            product.AddBulkVariants(variantsBag);

            // Add product to the list
            products.Add(product);
        }

        return products;
    }
}
// for (int j = 0; j < variantCount; j++)
// {
//     varientFaker.CustomInstantiator(f =>
//         ProductVariant.Create(
//             new VariantId(Guid.NewGuid()),
//             product.ProductId,
//             f.Commerce.Categories(1).First()
//         )
//     );
//     var variants = varientFaker.Generate(variantCount);
//     product.AddBulkVariants(variants);
// }
