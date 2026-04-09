using Auction.Core.Entity;
using Auction.Core.Interface.Repository;
using Auction.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Auction.Data.Repository;

public class LotRepository(ApplicationDbContext context) : BaseRepository<Lot>(context), ILotRepository
{
    public async Task<IEnumerable<Lot>> GetActiveLotsByAuctionAsync(int auctionId)
    {
        return await Context.Lots
            .AsNoTracking()
            .Where(x => x.AuctionId == auctionId && x.IsActive == true)
            .OrderBy(x => x.IdLot)
            .ToListAsync();
    }

    public async Task<Lot?> GetWithBidsAsync(int lotId)
    {
        return await Context.Lots
            .Include(x => x.Auction)
            .Include(x => x.Bids.OrderByDescending(b => b.Value))
                .ThenInclude(b => b.UserClient)
            .FirstOrDefaultAsync(x => x.IdLot == lotId);
    }
}
