using Auction.Core.Entity;
using Auction.Core.Interface.Repository;
using Auction.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Auction.Data.Repository;

public class UserClientRepository(ApplicationDbContext context) : BaseRepository<UserClient>(context), IUserClientRepository
{
    public async Task<UserClient?> GetByEmailAsync(string email)
    {
        return await Context.UserClients.FirstOrDefaultAsync(x => x.Email == email);
    }
}
