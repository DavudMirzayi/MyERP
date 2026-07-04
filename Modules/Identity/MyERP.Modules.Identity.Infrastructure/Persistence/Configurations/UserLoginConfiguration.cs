using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyERP.Modules.Identity.Domain.Entities;

namespace MyERP.Modules.Identity.Infrastructure.Persistence.Configurations
{

    namespace MyERP.Modules.Identity.Infrastructure.Persistence.Configurations
    {
        public sealed class UserLoginConfiguration : IEntityTypeConfiguration<UserLogin>
        {
            public void Configure(EntityTypeBuilder<UserLogin> builder)
            {
                builder.ToTable("UserLogins");

                builder.HasKey(x => x.Id);

                builder.Property(x => x.UserId)
                    .IsRequired();

                builder.Property(x => x.LoginProvider)
                    .HasMaxLength(100)
                    .IsRequired();

                builder.Property(x => x.ProviderKey)
                    .HasMaxLength(200)
                    .IsRequired();

                builder.Property(x => x.DisplayName)
                    .HasMaxLength(200);

                builder.Property(x => x.LinkedAt)
                    .IsRequired();

                builder.HasIndex(x => new { x.UserId, x.LoginProvider, x.ProviderKey })
                    .IsUnique();

                builder.HasIndex(x => x.UserId);
            }
        }
    }


}
