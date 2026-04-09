namespace Auction.Core.Dto.Request;

public class CreateAuctionRequestDto
{
    public string Title { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public int AuctionStatusId { get; set; } = 2;
}
