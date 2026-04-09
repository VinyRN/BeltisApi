using Auction.Core.Entity;

namespace Auction.Core.Interface.Repository;

public interface IAuctionRepository : IBaseRepository<Entity.Auction> // Fully qualify the Auction class to avoid ambiguity
{
    Task<Entity.Auction?> GetWithLotsAsync(int idAuction);
    Task<Entity.Auction?> GetForResultAsync(int idAuction);
    Task<IEnumerable<Entity.Auction>> GetAvailableAsync();
}
