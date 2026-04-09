using Auction.Core.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Auction.Data.Mappings;

public class AuctionBidMap : IEntityTypeConfiguration<AuctionBid>
{
    public void Configure(EntityTypeBuilder<AuctionBid> builder)
    {
        builder.ToTable("AuctionBid");
        builder.HasKey(x => x.IdAuctionBid);

        builder.Property(x => x.IdAuctionBid).HasColumnName("idAuctionBid");
        builder.Property(x => x.UserClientId).HasColumnName("UserClientId");
        builder.Property(x => x.IdLot).HasColumnName("idLot");
        builder.Property(x => x.AuctionId).HasColumnName("AuctionId");
        builder.Property(x => x.Date).HasColumnName("Date");
        builder.Property(x => x.Value).HasColumnName("Value").HasColumnType("decimal(18,2)");

        builder.HasOne(x => x.UserClient)
            .WithMany(x => x.Bids)
            .HasForeignKey(x => x.UserClientId);

        builder.HasOne(x => x.Lot)
            .WithMany(x => x.Bids)
            .HasForeignKey(x => x.IdLot);

        builder.HasOne(x => x.Auction)
            .WithMany(x => x.Bids)
            .HasForeignKey(x => x.AuctionId);
    }
}
