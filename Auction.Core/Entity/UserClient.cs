namespace Auction.Core.Entity;

public class UserClient
{
    public int IdUserClient { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Password2 { get; set; }

    public ICollection<AuctionBid> Bids { get; set; } = new List<AuctionBid>();
}
