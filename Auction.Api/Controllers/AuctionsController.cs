using Auction.Core.Dto.Request;
using Auction.Core.Dto.Response;
using Auction.Core.Interface.Service;
using Microsoft.AspNetCore.Mvc;

namespace Auction.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuctionsController : ControllerBase
{
    private readonly IAuctionService _auctionService;

    public AuctionsController(IAuctionService auctionService)
    {
        _auctionService = auctionService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ReturnResponseDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateAuctionRequestDto request)
    {
        var response = await _auctionService.CreateAsync(request);
        return StatusCode(response.StatusCode, response);
    }

    [HttpPut("{idAuction:int}")]
    public async Task<IActionResult> Update(int idAuction, [FromBody] UpdateAuctionRequestDto request)
    {
        var response = await _auctionService.UpdateAsync(idAuction, request);
        return StatusCode(response.StatusCode, response);
    }

    [HttpDelete("{idAuction:int}")]
    public async Task<IActionResult> Delete(int idAuction)
    {
        var response = await _auctionService.DeleteAsync(idAuction);
        return StatusCode(response.StatusCode, response);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var response = await _auctionService.GetAllAsync();
        return StatusCode(response.StatusCode, response);
    }

    [HttpGet("{idAuction:int}")]
    public async Task<IActionResult> GetById(int idAuction)
    {
        var response = await _auctionService.GetByIdAsync(idAuction);
        return StatusCode(response.StatusCode, response);
    }

    [HttpGet("available")]
    public async Task<IActionResult> GetAvailable()
    {
        var response = await _auctionService.GetAvailableAsync();
        return StatusCode(response.StatusCode, response);
    }

    [HttpPost("{idAuction:int}/close")]
    public async Task<IActionResult> Close(int idAuction)
    {
        var response = await _auctionService.CloseAsync(idAuction);
        return StatusCode(response.StatusCode, response);
    }

    [HttpGet("{idAuction:int}/results")]
    public async Task<IActionResult> Results(int idAuction)
    {
        var response = await _auctionService.GetResultsAsync(idAuction);
        return StatusCode(response.StatusCode, response);
    }
}
