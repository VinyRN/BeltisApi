using Auction.Core.Dto.Request;
using Auction.Core.Dto.Response;
using Auction.Core.Entity;
using Auction.Core.Enum;
using Auction.Core.Interface.Repository;
using Auction.Core.Interface.Service;
using FluentValidation;

namespace Auction.Service;

public class AuctionService : IAuctionService
{
    private readonly IAuctionRepository _auctionRepository;
    private readonly IStatusAuctionRepository _statusAuctionRepository;
    private readonly IValidator<CreateAuctionRequestDto> _createValidator;
    private readonly IValidator<UpdateAuctionRequestDto> _updateValidator;

    public AuctionService(
        IAuctionRepository auctionRepository,
        IStatusAuctionRepository statusAuctionRepository,
        IValidator<CreateAuctionRequestDto> createValidator,
        IValidator<UpdateAuctionRequestDto> updateValidator)
    {
        _auctionRepository = auctionRepository;
        _statusAuctionRepository = statusAuctionRepository;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<ReturnResponseDto> CreateAsync(CreateAuctionRequestDto request)
    {
        var errors = await ValidationExtensions.ValidateAsync(request, _createValidator);
        if (errors.Any()) return ReturnResponseDto.Failure(errors.ToArray());

        var status = await _statusAuctionRepository.GetByIdAsync(request.AuctionStatusId);
        if (status is null) return ReturnResponseDto.NotFound("Status do leilao nao encontrado.");

        var entity = new Auction.Core.Entity.Auction
        {
            Title = request.Title,
            Date = request.Date,
            AuctionStatusId = request.AuctionStatusId
        };

        await _auctionRepository.CreateAsync(entity);
        await _auctionRepository.SaveAsync();

        return ReturnResponseDto.Success(entity, 201);
    }

    public async Task<ReturnResponseDto> UpdateAsync(int idAuction, UpdateAuctionRequestDto request)
    {
        var errors = await ValidationExtensions.ValidateAsync(request, _updateValidator);
        if (errors.Any()) return ReturnResponseDto.Failure(errors.ToArray());

        var auction = await _auctionRepository.GetByIdAsync(idAuction);
        if (auction is null) return ReturnResponseDto.NotFound("Leilao nao encontrado.");

        auction.Title = request.Title;
        auction.Date = request.Date;
        auction.AuctionStatusId = request.AuctionStatusId;

        await _auctionRepository.UpdateAsync(auction);
        await _auctionRepository.SaveAsync();

        return ReturnResponseDto.Success(auction);
    }

    public async Task<ReturnResponseDto> DeleteAsync(int idAuction)
    {
        var auction = await _auctionRepository.GetByIdAsync(idAuction);
        if (auction is null) return ReturnResponseDto.NotFound("Leilao nao encontrado.");

        await _auctionRepository.DeleteAsync(auction);
        await _auctionRepository.SaveAsync();

        return ReturnResponseDto.Success(new { Message = "Leilao removido com sucesso." });
    }

    public async Task<ReturnResponseDto> GetAllAsync()
    {
        var items = await _auctionRepository.GetAllAsync();
        return ReturnResponseDto.Success(items);
    }

    public async Task<ReturnResponseDto> GetByIdAsync(int idAuction)
    {
        var auction = await _auctionRepository.GetWithLotsAsync(idAuction);
        return auction is null
            ? ReturnResponseDto.NotFound("Leilao nao encontrado.")
            : ReturnResponseDto.Success(auction);
    }

    public async Task<ReturnResponseDto> GetAvailableAsync()
    {
        var auctions = await _auctionRepository.GetAvailableAsync();
        return ReturnResponseDto.Success(auctions);
    }

    public async Task<ReturnResponseDto> CloseAsync(int idAuction)
    {
        var auction = await _auctionRepository.GetWithLotsAsync(idAuction);
        if (auction is null) return ReturnResponseDto.NotFound("Leilao nao encontrado.");

        if (auction.AuctionStatusId == (int)AuctionStatusType.Closed)
            return ReturnResponseDto.Failure("O leilao ja esta encerrado.");

        auction.AuctionStatusId = (int)AuctionStatusType.Closed;
        foreach (var lot in auction.Lots)
        {
            lot.IsActive = false;
        }

        await _auctionRepository.UpdateAsync(auction);
        await _auctionRepository.SaveAsync();

        return ReturnResponseDto.Success(new { Message = "Leilao encerrado com sucesso." });
    }

    public async Task<ReturnResponseDto> GetResultsAsync(int idAuction)
    {
        var auction = await _auctionRepository.GetForResultAsync(idAuction);
        if (auction is null) return ReturnResponseDto.NotFound("Leilao nao encontrado.");

        var response = new AuctionResultResponseDto
        {
            AuctionId = auction.IdAuction,
            AuctionTitle = auction.Title ?? string.Empty,
            Lots = auction.Lots.Select(lot =>
            {
                var winner = lot.Bids.OrderByDescending(b => b.Value).ThenByDescending(b => b.Date).FirstOrDefault();
                return new LotResultResponseDto
                {
                    LotId = lot.IdLot,
                    LotTitle = lot.Title ?? string.Empty,
                    WinningValue = winner?.Value,
                    WinnerUserId = winner?.UserClientId,
                    WinnerName = winner?.UserClient?.Name,
                    WinnerEmail = winner?.UserClient?.Email
                };
            }).ToList()
        };

        return ReturnResponseDto.Success(response);
    }
}
