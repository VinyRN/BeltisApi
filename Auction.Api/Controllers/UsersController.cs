using Auction.Core.Dto.Request;
using Auction.Core.Interface.Service;
using Microsoft.AspNetCore.Mvc;

namespace Auction.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserClientService _userClientService;

    public UsersController(IUserClientService userClientService)
    {
        _userClientService = userClientService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserRequestDto request)
    {
        var response = await _userClientService.RegisterAsync(request);
        return StatusCode(response.StatusCode, response);
    }
}
