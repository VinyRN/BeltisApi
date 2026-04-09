namespace Auction.Core.Dto.Request;

public class UpdateAuctionRequestDto
{
    public string Title { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public int AuctionStatusId { get; set; }
}
