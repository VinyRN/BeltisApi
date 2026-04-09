namespace Auction.Core.Dto.Request;

public class CreateLotRequestDto
{
    public int AuctionId { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;
}
