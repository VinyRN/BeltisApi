using Auction.Core.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Auction.Data.Mappings;

public class LotMap : IEntityTypeConfiguration<Lot>
{
    public void Configure(EntityTypeBuilder<Lot> builder)
    {
        builder.ToTable("Lot");
        builder.HasKey(x => x.IdLot);

        builder.Property(x => x.IdLot).HasColumnName("idLot");
        builder.Property(x => x.AuctionId).HasColumnName("AuctionId");
        builder.Property(x => x.Title).HasColumnName("Title").HasMaxLength(150);
        builder.Property(x => x.Price).HasColumnName("Price").HasColumnType("decimal(18,2)");
        builder.Property(x => x.IsActive).HasColumnName("IsActive");

        builder.HasOne(x => x.Auction)
            .WithMany(x => x.Lots)
            .HasForeignKey(x => x.AuctionId);
    }
}
