using Auction.Core.Dto.Request;
using Auction.Core.Interface.Service;
using Microsoft.AspNetCore.Mvc;

namespace Auction.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BidsController : ControllerBase
{
    private readonly IBidService _bidService;

    public BidsController(IBidService bidService)
    {
        _bidService = bidService;
    }

    [HttpPost]
    public async Task<IActionResult> PlaceBid([FromBody] PlaceBidRequestDto request)
    {
        var response = await _bidService.PlaceBidAsync(request);
        return StatusCode(response.StatusCode, response);
    }
}
