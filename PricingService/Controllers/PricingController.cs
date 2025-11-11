using Microsoft.AspNetCore.Mvc;
using PricingService.Application.Service.Price;

namespace PricingService.Api.Controllers;

[ApiController]
[Route("api/inventories")]
public sealed class PricingController : ControllerBase
{
    private readonly IPricingService _pricing;

    public PricingController(IPricingService pricing)
    {
        _pricing = pricing;
    }



    // GET: /api/inventories/{inventoryId}/prices
    [HttpGet("{inventoryId:int}/prices")]
    public ActionResult GetPrices([FromRoute] int inventoryId)
    {
        var list = _pricing.GetProductsPrices(inventoryId);
        return Ok(list);


    }
}
