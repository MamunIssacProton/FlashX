using Asp.Versioning;
using FlashX.Core.Domain.Shops.ValueObjects;
using FlashX.Infrastructure.Queries.Products.ListShopProducts;
using FlashX.Infrastructure.Queries.Shops.GetShop;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FlashX.Api.Controllers.Products.ListProducts;

[Route("v{version:apiVersion}/shops/{shopId}/products")]
[ApiVersion("1.0")]
[ApiController]
public class ShopController : ControllerBase
{
    [HttpGet()]
    public async Task<IActionResult> Post(
        [FromRoute] Guid shopId,
        [FromServices] IMediator mediator
    )
    {
        var shop = await mediator.Send(new GetShopQuery(new ShopId(shopId)));
        if (shop == null)
            return NotFound("Shop does not exists");

        var result = await mediator.Send(new ListShopProductsQuery(shop.ShopId));
        return Ok(result);
    }
}
