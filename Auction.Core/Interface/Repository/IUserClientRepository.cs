using Auction.Core.Entity;

namespace Auction.Core.Interface.Repository;

public interface IUserClientRepository : IBaseRepository<UserClient>
{
    Task<UserClient?> GetByEmailAsync(string email);
}
