using Auction.Core.Dto.Request;
using Auction.Core.Dto.Response;

namespace Auction.Core.Interface.Service;

public interface IAuctionService
{
    Task<ReturnResponseDto> CreateAsync(CreateAuctionRequestDto request);
    Task<ReturnResponseDto> UpdateAsync(int idAuction, UpdateAuctionRequestDto request);
    Task<ReturnResponseDto> DeleteAsync(int idAuction);
    Task<ReturnResponseDto> GetByIdAsync(int idAuction);
    Task<ReturnResponseDto> GetAllAsync();
    Task<ReturnResponseDto> GetAvailableAsync();
    Task<ReturnResponseDto> CloseAsync(int idAuction);
    Task<ReturnResponseDto> GetResultsAsync(int idAuction);
}
