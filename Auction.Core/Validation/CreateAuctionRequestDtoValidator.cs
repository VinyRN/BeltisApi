using Auction.Core.Dto.Request;
using FluentValidation;

namespace Auction.Core.Validation;

public class CreateAuctionRequestDtoValidator : AbstractValidator<CreateAuctionRequestDto>
{
    public CreateAuctionRequestDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Date).NotEmpty();
    }
}
