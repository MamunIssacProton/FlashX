using Asp.Versioning;
using FlashX.Core.Domain.Campaigns.ValueObjects;
using FlashX.Core.Domain.Shops.ValueObjects;
using FlashX.Infrastructure.Commands.Campaigns.AddCampaign;
using FlashX.Infrastructure.Queries.Shops.GetShop;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FlashX.Api.Controllers.Campaigns.AddCampaign;

[Route("v{version:apiVersion}/shops/{shopId}/campaigns")]
[ApiVersion("1.0")]
[ApiController]
public class CampaignController : ControllerBase
{
    [HttpPost("add")]
    public async Task<IActionResult> Post(
        [FromRoute] Guid shopId,
        [FromForm] string title,
        [FromForm] CampaignActionType actionType,
        [FromForm] decimal discountPercentage,
        [FromServices] IMediator mediator,
        [FromForm] DateTime? startAt,
        [FromForm] DateTime? endAt = null
    )
    {
        var shop = await mediator.Send(new GetShopQuery(new ShopId(shopId)));
        if (shop == null)
            return NotFound("Shop does not exists");

        var campaignTitle = new CampaignTitle(title);

        await mediator.Send(
            new AddCampaignCommand(
                shop,
                campaignTitle,
                startAt ?? DateTime.UtcNow.AddHours(1),
                actionType,
                discountPercentage,
                endAt
            )
        );
        return Ok();
    }
}
