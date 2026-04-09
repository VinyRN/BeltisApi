using Auction.Core.Dto.Request;
using FluentValidation;

namespace Auction.Core.Validation;

public class CreateLotRequestDtoValidator : AbstractValidator<CreateLotRequestDto>
{
    public CreateLotRequestDtoValidator()
    {
        RuleFor(x => x.AuctionId).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Price).GreaterThan(0);
    }
}
