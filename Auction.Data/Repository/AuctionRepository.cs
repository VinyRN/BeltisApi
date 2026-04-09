using Auction.Core.Entity;
using Auction.Core.Interface.Repository;
using Auction.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Auction.Data.Repository;

public class AuctionRepository(ApplicationDbContext context) : BaseRepository<Auction.Core.Entity.Auction>(context), IAuctionRepository
{
    public async Task<IEnumerable<Auction.Core.Entity.Auction>> GetAvailableAsync()
    {
        return await Context.Auctions
            .AsNoTracking()
            .Include(x => x.StatusAuction)
            .Where(x => x.AuctionStatusId == 2)
            .OrderBy(x => x.Date)
            .ToListAsync();
    }

    public async Task<Auction.Core.Entity.Auction?> GetWithLotsAsync(int idAuction)
    {
        return await Context.Auctions
            .Include(x => x.StatusAuction)
            .Include(x => x.Lots)
            .FirstOrDefaultAsync(x => x.IdAuction == idAuction);
    }

    public async Task<Auction.Core.Entity.Auction?> GetForResultAsync(int idAuction)
    {
        return await Context.Auctions
            .AsNoTracking()
            .Include(x => x.Lots)
                .ThenInclude(l => l.Bids.OrderByDescending(b => b.Value))
                    .ThenInclude(b => b.UserClient)
            .FirstOrDefaultAsync(x => x.IdAuction == idAuction);
    }
}
