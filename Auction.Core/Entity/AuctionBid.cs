namespace Auction.Core.Entity;

public class AuctionBid
{
    public int IdAuctionBid { get; set; }
    public int? UserClientId { get; set; }
    public int? IdLot { get; set; }
    public int? AuctionId { get; set; }
    public DateTime? Date { get; set; }
    public decimal? Value { get; set; }

    public UserClient? UserClient { get; set; }
    public Lot? Lot { get; set; }
    public Auction? Auction { get; set; }
}
