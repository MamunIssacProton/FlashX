using Asp.Versioning;
using FlashX.Infrastructure.Commands.Shops.CreateShopCommand;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FlashX.Api.Controllers;

[Route("v{version:apiVersion}/shops")]
[ApiVersion("1.0")]
[ApiController]
public class ShopController : ControllerBase
{
    [HttpPost("create")]
    public async Task<IActionResult> Post(
        [FromForm] int numberOfShops,
        [FromServices] IMediator mediator
    )
    {
        await mediator.Send(new CreateShopCommand(numberOfShops));
        return Ok();
    }
}
