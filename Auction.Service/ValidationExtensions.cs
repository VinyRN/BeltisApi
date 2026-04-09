using FluentValidation;

namespace Auction.Service;

public static class ValidationExtensions
{
    public static async Task<List<string>> ValidateAsync<T>(T model, IValidator<T> validator)
    {
        var result = await validator.ValidateAsync(model);
        return result.IsValid
            ? new List<string>()
            : result.Errors.Select(x => x.ErrorMessage).ToList();
    }
}
