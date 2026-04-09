using Auction.Core.Dto.Request;
using FluentValidation;

namespace Auction.Core.Validation;

public class PlaceBidRequestDtoValidator : AbstractValidator<PlaceBidRequestDto>
{
    public PlaceBidRequestDtoValidator()
    {
        RuleFor(x => x.UserClientId).GreaterThan(0);
        RuleFor(x => x.AuctionId).GreaterThan(0);
        RuleFor(x => x.LotId).GreaterThan(0);
        RuleFor(x => x.Value).GreaterThan(0);
    }
}
