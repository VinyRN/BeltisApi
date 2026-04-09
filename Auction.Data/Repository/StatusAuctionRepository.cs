using Auction.Core.Entity;
using Auction.Core.Interface.Repository;
using Auction.Data.Context;

namespace Auction.Data.Repository;

public class StatusAuctionRepository(ApplicationDbContext context) : BaseRepository<StatusAuction>(context), IStatusAuctionRepository
{
}
