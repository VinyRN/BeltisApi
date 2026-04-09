using Auction.Core.Dto.Request;
using FluentValidation;

namespace Auction.Core.Validation;

public class UpdateAuctionRequestDtoValidator : AbstractValidator<UpdateAuctionRequestDto>
{
    public UpdateAuctionRequestDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Date).NotEmpty();
        RuleFor(x => x.AuctionStatusId).GreaterThan(0);
    }
}
