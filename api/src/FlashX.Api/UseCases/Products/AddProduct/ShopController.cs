using Asp.Versioning;
using FlashX.Core.Domain.Shops.ValueObjects;
using FlashX.Infrastructure.Commands.Products.AddProduct;
using FlashX.Infrastructure.Queries.Shops.GetShop;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FlashX.Api.Controllers.Products.AddProduct;

[Route("v{version:apiVersion}/shops/{shopId}/products")]
[ApiVersion("1.0")]
[ApiController]
public class ShopController : ControllerBase
{
    [HttpPost("add")]
    public async Task<IActionResult> Post(
        [FromRoute] Guid shopId,
        [FromForm] int numberOfProducts,
        [FromServices] IMediator mediator
    )
    {
        var shop = await mediator.Send(new GetShopQuery(new ShopId(shopId)));
        if (shop == null)
            return NotFound("Shop does not exists");

        await mediator.Send(new AddProductCommand(shop, numberOfProducts));
        return Ok();
    }
}
