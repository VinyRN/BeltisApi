using Auction.Core.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Auction.Data.Mappings;

public class AuctionMap : IEntityTypeConfiguration<Auction.Core.Entity.Auction>
{
    public void Configure(EntityTypeBuilder<Auction.Core.Entity.Auction> builder)
    {
        builder.ToTable("Auction");
        builder.HasKey(x => x.IdAuction);

        builder.Property(x => x.IdAuction).HasColumnName("idAuction");
        builder.Property(x => x.AuctionStatusId).HasColumnName("AuctionStatusId");
        builder.Property(x => x.Title).HasColumnName("Title").HasMaxLength(50);
        builder.Property(x => x.Date).HasColumnName("Date");

        builder.HasOne(x => x.StatusAuction)
            .WithMany(x => x.Auctions)
            .HasForeignKey(x => x.AuctionStatusId);
    }
}
