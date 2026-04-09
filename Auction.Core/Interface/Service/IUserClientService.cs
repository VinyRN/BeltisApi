using Auction.Core.Dto.Request;
using Auction.Core.Dto.Response;

namespace Auction.Core.Interface.Service;

public interface IUserClientService
{
    Task<ReturnResponseDto> RegisterAsync(RegisterUserRequestDto request);
}
