namespace Auction.Core.Entity;

public class Auction
{
    public int IdAuction { get; set; }
    public int? AuctionStatusId { get; set; }
    public string? Title { get; set; }
    public DateTime? Date { get; set; }

    public StatusAuction? StatusAuction { get; set; }
    public ICollection<Lot> Lots { get; set; } = new List<Lot>();
    public ICollection<AuctionBid> Bids { get; set; } = new List<AuctionBid>();
}
