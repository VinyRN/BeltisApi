using Auction.Core.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Auction.Data.Mappings;

public class StatusAuctionMap : IEntityTypeConfiguration<StatusAuction>
{
    public void Configure(EntityTypeBuilder<StatusAuction> builder)
    {
        builder.ToTable("StatusAuction");
        builder.HasKey(x => x.IdAuctionStatus);

        builder.Property(x => x.IdAuctionStatus).HasColumnName("idAuctionStatus");
        builder.Property(x => x.Name).HasColumnName("Name").HasMaxLength(20);
    }
}
