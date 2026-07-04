using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyERP.Modules.Identity.Domain.Entities;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Infrastructure.Persistence.Configurations
{

    public sealed class UserTokenConfiguration : IEntityTypeConfiguration<UserToken>
    {
        public void Configure(EntityTypeBuilder<UserToken> builder)
        {
            builder.ToTable("UserTokens");

            builder.HasKey(x => x.Id);

            builder.HasIndex(x => x.TokenHash).IsUnique();
            builder.HasIndex(x => new { x.UserId, x.TokenHash });
            builder.HasIndex(x => new { x.UserId, x.TokenType });
            builder.HasIndex(x => new { x.UserId, x.SessionId });
            builder.HasIndex(x => new { x.TokenType, x.ExpiresAtUtc });
            builder.HasIndex(x => x.ExpiresAtUtc);


            builder.Property(x => x.UserId).HasConversion(id => id.Value, value => UserId.Create(value)).IsRequired();

            builder.Property(x => x.TokenType).HasMaxLength(64).IsRequired();

            builder.Property(x => x.TokenHash).HasMaxLength(512).IsRequired();


            builder.Property(x => x.ExpiresAtUtc).IsRequired();

            builder.Property(x => x.RevokedAtUtc);

            builder.Property(x => x.ReplacedByTokenHash).HasMaxLength(200);

            builder.Property(x => x.SessionId).HasMaxLength(64);

            builder.Property(x => x.DeviceId).HasMaxLength(128);
            builder.Property(x => x.DeviceName).HasMaxLength(256);

            builder.Property(x => x.IpAddress).HasMaxLength(64);

            builder.Property(x => x.UserAgent).HasMaxLength(512);

            builder.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.RevocationReason).HasMaxLength(512);

            builder.Property(x => x.ReplacedByTokenHash).HasMaxLength(512);

        }
    }

}
