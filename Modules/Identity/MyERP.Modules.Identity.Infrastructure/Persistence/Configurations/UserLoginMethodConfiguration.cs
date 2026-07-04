using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyERP.Modules.Identity.Domain.Entities;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Infrastructure.Persistence.Configurations
{

    namespace MyERP.Modules.Identity.Infrastructure.Persistence.Configurations
    {
        public sealed class UserLoginMethodConfiguration : IEntityTypeConfiguration<UserLoginMethod>
        {
            public void Configure(EntityTypeBuilder<UserLoginMethod> builder)
            {
                builder.ToTable("UserLoginMethods");

                builder.HasKey(x => x.Id);

                builder.Property(x => x.UserId)
                    .HasConversion(
                        id => id.Value,
                        value => UserId.Create(value))
                    .IsRequired();

                builder.Property(x => x.Type)
                    .HasConversion<string>()
                    .HasMaxLength(50)
                    .IsRequired();

                builder.Property(x => x.ProviderIdentifier)
                    .HasMaxLength(200);

                builder.Property(x => x.PasswordHash)
                    .HasMaxLength(500);

                builder.Property(x => x.IsPrimary)
                    .IsRequired();

                builder.Property(x => x.CreatedAtUtc)
                    .IsRequired();

                builder.HasIndex(x => new { x.UserId, x.Type, x.ProviderIdentifier })
                    .IsUnique();

                builder.HasIndex(x => x.UserId);
            }
        }
    }


}
