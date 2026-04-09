using Auction.Core.Entity;
using Microsoft.EntityFrameworkCore;

namespace Auction.Data.Context;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Auction.Core.Entity.Auction> Auctions => Set<Auction.Core.Entity.Auction>();
    public DbSet<AuctionBid> AuctionBids => Set<AuctionBid>();
    public DbSet<Lot> Lots => Set<Lot>();
    public DbSet<StatusAuction> StatusAuctions => Set<StatusAuction>();
    public DbSet<UserClient> UserClients => Set<UserClient>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
