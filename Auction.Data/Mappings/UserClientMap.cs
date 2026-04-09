using Auction.Core.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Auction.Data.Mappings;

public class UserClientMap : IEntityTypeConfiguration<UserClient>
{
    public void Configure(EntityTypeBuilder<UserClient> builder)
    {
        builder.ToTable("UserClient");
        builder.HasKey(x => x.IdUserClient);

        builder.Property(x => x.IdUserClient).HasColumnName("idUserClient");
        builder.Property(x => x.Name).HasColumnName("Name").HasMaxLength(100);
        builder.Property(x => x.Email).HasColumnName("Email").HasMaxLength(50);
        builder.Property(x => x.Password2).HasColumnName("password_2").HasMaxLength(256);
    }
}
