using Auction.Core.Dto.Request;
using Auction.Core.Dto.Response;
using Auction.Core.Entity;
using Auction.Core.Interface.Repository;
using Auction.Core.Interface.Service;
using FluentValidation;
using System.Security.Cryptography;
using System.Text;

namespace Auction.Service;

public class UserClientService : IUserClientService
{
    private readonly IUserClientRepository _userClientRepository;
    private readonly IValidator<RegisterUserRequestDto> _validator;

    public UserClientService(IUserClientRepository userClientRepository, IValidator<RegisterUserRequestDto> validator)
    {
        _userClientRepository = userClientRepository;
        _validator = validator;
    }

    public async Task<ReturnResponseDto> RegisterAsync(RegisterUserRequestDto request)
    {
        var errors = await ValidationExtensions.ValidateAsync(request, _validator);
        if (errors.Any()) return ReturnResponseDto.Failure(errors.ToArray());

        var existing = await _userClientRepository.GetByEmailAsync(request.Email);
        if (existing is not null)
            return ReturnResponseDto.Failure("Ja existe um usuario cadastrado com este e-mail.");

        var entity = new UserClient
        {
            Name = request.Name,
            Email = request.Email,
            Password2 = ComputeSha256(request.Password)
        };

        await _userClientRepository.CreateAsync(entity);
        await _userClientRepository.SaveAsync();

        return ReturnResponseDto.Success(new { entity.IdUserClient, entity.Name, entity.Email }, 201);
    }

    private static string ComputeSha256(string value)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(bytes);
    }
}
