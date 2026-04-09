using Auction.Core.Entity;

namespace Auction.Core.Interface.Repository;

public interface ILotRepository : IBaseRepository<Lot>
{
    Task<IEnumerable<Lot>> GetActiveLotsByAuctionAsync(int auctionId);
    Task<Lot?> GetWithBidsAsync(int lotId);
}
