using Asp.Versioning;
using FlashX.Infrastructure.Queries.Shops.ListShops;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FlashX.Api.Controllers.Shops;

[Route("v{version:apiVersion}/shops")]
[ApiVersion("1.0")]
[ApiController]
public class ShopController : ControllerBase
{
    [HttpGet()]
    public async Task<IActionResult> Get([FromServices] IMediator mediator)
    {
        var result = await mediator.Send(new ListShopsQuery());
        return Ok(result);
    }
}
