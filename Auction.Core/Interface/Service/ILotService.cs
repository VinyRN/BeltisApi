using Auction.Core.Dto.Request;
using Auction.Core.Dto.Response;

namespace Auction.Core.Interface.Service;

public interface ILotService
{
    Task<ReturnResponseDto> CreateAsync(CreateLotRequestDto request);
    Task<ReturnResponseDto> GetActiveByAuctionAsync(int auctionId);
}
