using Auction.Core.Dto.Request;
using Auction.Core.Interface.Service;
using Microsoft.AspNetCore.Mvc;

namespace Auction.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LotsController : ControllerBase
{
    private readonly ILotService _lotService;

    public LotsController(ILotService lotService)
    {
        _lotService = lotService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateLotRequestDto request)
    {
        var response = await _lotService.CreateAsync(request);
        return StatusCode(response.StatusCode, response);
    }

    [HttpGet("auction/{auctionId:int}/active")]
    public async Task<IActionResult> GetActiveByAuction(int auctionId)
    {
        var response = await _lotService.GetActiveByAuctionAsync(auctionId);
        return StatusCode(response.StatusCode, response);
    }
}
