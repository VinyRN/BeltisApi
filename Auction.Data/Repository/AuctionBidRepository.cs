using Auction.Core.Entity;
using Auction.Core.Interface.Repository;
using Auction.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Auction.Data.Repository;

public class AuctionBidRepository(ApplicationDbContext context) : BaseRepository<AuctionBid>(context), IAuctionBidRepository
{
    public async Task<IEnumerable<AuctionBid>> GetBidsByAuctionAsync(int auctionId)
    {
        return await Context.AuctionBids
            .AsNoTracking()
            .Where(x => x.AuctionId == auctionId)
            .OrderByDescending(x => x.Value)
            .ToListAsync();
    }

    public async Task<AuctionBid?> GetHighestBidByLotAsync(int lotId)
    {
        return await Context.AuctionBids
            .Include(x => x.UserClient)
            .Where(x => x.IdLot == lotId)
            .OrderByDescending(x => x.Value)
            .ThenByDescending(x => x.Date)
            .FirstOrDefaultAsync();
    }
}
