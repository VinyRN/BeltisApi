namespace Auction.Core.Entity;

public class StatusAuction
{
    public int IdAuctionStatus { get; set; }
    public string? Name { get; set; }

    public ICollection<Auction> Auctions { get; set; } = new List<Auction>();
}
