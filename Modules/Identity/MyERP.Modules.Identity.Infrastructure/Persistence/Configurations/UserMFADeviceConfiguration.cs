using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyERP.Modules.Identity.Domain.Entities;
using MyERP.Modules.Identity.Domain.ValueObjects;


    namespace MyERP.Modules.Identity.Infrastructure.Persistence.Configurations
    {
        public sealed class UserMFADeviceConfiguration : IEntityTypeConfiguration<UserMFADevice>
        {
            public void Configure(EntityTypeBuilder<UserMFADevice> builder)
            {
                builder.ToTable("UserMFADevices");

                builder.HasKey(x => x.Id);

                builder.Property(x => x.UserId)
                    .HasConversion(
                        id => id.Value,
                        value => UserId.Create(value))
                    .IsRequired();

                builder.Property(x => x.DeviceName)
                    .HasMaxLength(100)
                    .IsRequired();

                builder.Property(x => x.SecretOrKey)
                    .HasMaxLength(500)
                    .IsRequired();

                builder.Property(x => x.DeviceType)
                    .HasMaxLength(50)
                    .IsRequired();

                builder.Property(x => x.CreatedAtUtc)
                    .IsRequired();

                builder.HasIndex(x => x.UserId);
            }
        }
    }


