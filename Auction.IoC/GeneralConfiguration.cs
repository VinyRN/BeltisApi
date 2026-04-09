using Auction.Core.Dto.Response;
using Auction.Core.Interface.Repository;
using Auction.Core.Interface.Service;
using Auction.Core.Validation;
using Auction.Data.Repository;
using Auction.Service;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Auction.IoC;

public static class GeneralConfiguration
{
    public static void AddGeneralRepositoryConfiguration(this IServiceCollection services)
    {
        services.AddScoped<IAuctionRepository, AuctionRepository>();
        services.AddScoped<ILotRepository, LotRepository>();
        services.AddScoped<IAuctionBidRepository, AuctionBidRepository>();
        services.AddScoped<IUserClientRepository, UserClientRepository>();
        services.AddScoped<IStatusAuctionRepository, StatusAuctionRepository>();
    }

    public static void AddGeneralServiceConfiguration(this IServiceCollection services)
    {
        services.AddScoped<IAuctionService, AuctionService>();
        services.AddScoped<ILotService, LotService>();
        services.AddScoped<IUserClientService, UserClientService>();
        services.AddScoped<IBidService, BidService>();
    }

    public static void AddGeneralValidationConfiguration(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CreateAuctionRequestDtoValidator>();
    }
    public static void AddAdapterSettings(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ConfigSectionBid>(configuration.GetSection("ConfigSectionBid"));

    }
}
