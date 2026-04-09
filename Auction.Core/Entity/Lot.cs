namespace Auction.Core.Entity;

public class Lot
{
    public int IdLot { get; set; }
    public int? AuctionId { get; set; }
    public string? Title { get; set; }
    public decimal? Price { get; set; }
    public bool? IsActive { get; set; }

    public Auction? Auction { get; set; }
    public ICollection<AuctionBid> Bids { get; set; } = new List<AuctionBid>();
}
