namespace Auction.Core.Dto.Response;

public class AuctionResultResponseDto
{
    public int AuctionId { get; set; }
    public string AuctionTitle { get; set; } = string.Empty;
    public List<LotResultResponseDto> Lots { get; set; } = new();
}

public class LotResultResponseDto
{
    public int LotId { get; set; }
    public string LotTitle { get; set; } = string.Empty;
    public decimal? WinningValue { get; set; }
    public int? WinnerUserId { get; set; }
    public string? WinnerName { get; set; }
    public string? WinnerEmail { get; set; }
}
