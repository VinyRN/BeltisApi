using Auction.Core.Dto.Request;
using Auction.Core.Dto.Response;
using Auction.Core.Entity;
using Auction.Core.Enum;
using Auction.Core.Interface.Repository;
using Auction.Core.Interface.Service;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace Auction.Service;

public class BidService : IBidService
{
    
    private readonly IUserClientRepository _userClientRepository;
    private readonly IAuctionRepository _auctionRepository;
    private readonly ILotRepository _lotRepository;
    private readonly ConfigSectionBid _configSectionBid;
    private readonly IAuctionBidRepository _auctionBidRepository;
    private readonly IValidator<PlaceBidRequestDto> _validator;

    public BidService(
        IUserClientRepository userClientRepository,
        IAuctionRepository auctionRepository,
        IOptions<ConfigSectionBid> configSectionBid,
        ILotRepository lotRepository,
        IAuctionBidRepository auctionBidRepository,
        IValidator<PlaceBidRequestDto> validator)
    {
        _userClientRepository = userClientRepository;
        _auctionRepository = auctionRepository;
        _lotRepository = lotRepository;
        _configSectionBid = configSectionBid.Value;
        _auctionBidRepository = auctionBidRepository;
        _validator = validator;
    }

    public async Task<ReturnResponseDto> PlaceBidAsync(PlaceBidRequestDto request)
    {
        var errors = await ValidationExtensions.ValidateAsync(request, _validator);
        if (errors.Any()) return ReturnResponseDto.Failure(errors.ToArray());

        var user = await _userClientRepository.GetByIdAsync(request.UserClientId);
        if (user is null) return ReturnResponseDto.NotFound("Usuario nao encontrado.");

        var auction = await _auctionRepository.GetByIdAsync(request.AuctionId);
        if (auction is null) return ReturnResponseDto.NotFound("Leilao nao encontrado.");
        if (auction.AuctionStatusId == (int)AuctionStatusType.Closed)
            return ReturnResponseDto.Failure("Nao e permitido dar lances em leiloes encerrados.");

        var lot = await _lotRepository.GetWithBidsAsync(request.LotId);
        if (lot is null || lot.AuctionId != request.AuctionId)
            return ReturnResponseDto.NotFound("Lote nao encontrado para o leilao informado.");

        if (lot.IsActive != true)
            return ReturnResponseDto.Failure("Nao e permitido dar lance em lote inativo.");

        var highestBid = lot.Bids.OrderByDescending(x => x.Value).ThenByDescending(x => x.Date).FirstOrDefault();
        var minimumRequired = highestBid?.Value is decimal current ? current + _configSectionBid.MinimumIncrement : (lot.Price ?? 0m) + _configSectionBid.MinimumIncrement;

        if (request.Value < minimumRequired)
            return ReturnResponseDto.Failure($"O lance minimo aceito para este lote e {minimumRequired:N2}.");

        if (highestBid?.UserClientId == request.UserClientId)
            return ReturnResponseDto.Failure("O seu lance ja e o vencedor atual. Nao e permitido cobrir o proprio lance.");

        var bid = new AuctionBid
        {
            AuctionId = request.AuctionId,
            IdLot = request.LotId,
            UserClientId = request.UserClientId,
            Value = request.Value,
            Date = DateTime.UtcNow
        };

        await _auctionBidRepository.CreateAsync(bid);
        await _auctionBidRepository.SaveAsync();

        return ReturnResponseDto.Success(new
        {
            bid.IdAuctionBid,
            bid.AuctionId,
            LotId = bid.IdLot,
            bid.UserClientId,
            bid.Value,
            bid.Date,
            _configSectionBid.MinimumIncrement
        }, 201);
    }
}
