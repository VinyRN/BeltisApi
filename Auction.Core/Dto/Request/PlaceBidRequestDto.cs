namespace Auction.Core.Dto.Request;

public class PlaceBidRequestDto
{
    public int UserClientId { get; set; }
    public int AuctionId { get; set; }
    public int LotId { get; set; }
    public decimal Value { get; set; }
}
