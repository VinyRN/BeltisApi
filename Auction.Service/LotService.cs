using Auction.Core.Dto.Request;
using Auction.Core.Dto.Response;
using Auction.Core.Entity;
using Auction.Core.Interface.Repository;
using Auction.Core.Interface.Service;
using FluentValidation;

namespace Auction.Service;

public class LotService : ILotService
{
    private readonly IAuctionRepository _auctionRepository;
    private readonly ILotRepository _lotRepository;
    private readonly IValidator<CreateLotRequestDto> _validator;

    public LotService(IAuctionRepository auctionRepository, ILotRepository lotRepository, IValidator<CreateLotRequestDto> validator)
    {
        _auctionRepository = auctionRepository;
        _lotRepository = lotRepository;
        _validator = validator;
    }

    public async Task<ReturnResponseDto> CreateAsync(CreateLotRequestDto request)
    {
        var errors = await ValidationExtensions.ValidateAsync(request, _validator);
        if (errors.Any()) return ReturnResponseDto.Failure(errors.ToArray());

        var auction = await _auctionRepository.GetByIdAsync(request.AuctionId);
        if (auction is null) return ReturnResponseDto.NotFound("Leilao nao encontrado para vincular o lote.");

        var entity = new Lot
        {
            AuctionId = request.AuctionId,
            Title = request.Title,
            Price = request.Price,
            IsActive = request.IsActive
        };

        await _lotRepository.CreateAsync(entity);
        await _lotRepository.SaveAsync();

        return ReturnResponseDto.Success(entity, 201);
    }

    public async Task<ReturnResponseDto> GetActiveByAuctionAsync(int auctionId)
    {
        var lots = await _lotRepository.GetActiveLotsByAuctionAsync(auctionId);
        return ReturnResponseDto.Success(lots);
    }
}
