using Auction.Core.Entity;

namespace Auction.Core.Interface.Repository;

public interface IAuctionBidRepository : IBaseRepository<AuctionBid>
{
    Task<AuctionBid?> GetHighestBidByLotAsync(int lotId);
    Task<IEnumerable<AuctionBid>> GetBidsByAuctionAsync(int auctionId);
}
