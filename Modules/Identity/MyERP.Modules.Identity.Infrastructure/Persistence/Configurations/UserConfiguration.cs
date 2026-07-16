using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyERP.Modules.Identity.Domain.Entities;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Infrastructure.Persistence.Configurations
{
    public sealed class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasConversion(
                    id => id.Value,
                    value => UserId.Create(value));

            builder.Property(x => x.UserName)
                .HasConversion(
                    userName => userName.Value,
                    value => UserName.Create(value).Value)
                .HasMaxLength(50)
                .IsRequired();


            builder.Property(x => x.TenantId)
                .HasConversion(
                    id => id.Value,
                    value => TenantId.Create(value))
                .IsRequired();

            builder.OwnsOne(x => x.FullName, fullNameBuilder =>
            {
                fullNameBuilder.Property(x => x.FirstName)
                    .HasColumnName("FirstName")
                    .HasMaxLength(100)
                    .IsRequired();

                fullNameBuilder.Property(x => x.LastName)
                    .HasColumnName("LastName")
                    .HasMaxLength(100)
                    .IsRequired();
            });


            builder.Property(x => x.Email)
                .HasConversion(
                    email => email.Value,
                    value => Email.Create(value).Value)
                .HasMaxLength(256)
                .IsRequired();

            builder.Property(x => x.MobileNumber)
                .HasConversion<string?>(
                    phone => phone == null ? null : phone.Value,
                    value => value == null ? null : MobileNumber.Create(value).Value)
                .HasMaxLength(20);

            builder.Property(x => x.NationalCode)
                .HasConversion<string?>(
                    code => code == null ? null : code.Value,
                    value => value == null ? null : NationalCode.Create(value).Value)
                .HasMaxLength(20);

            builder.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.EmailConfirmed)
                .IsRequired();

            builder.Property(x => x.MobileConfirmed)
                .IsRequired();

            builder.Property(x => x.MfaEnabled)
                .IsRequired();

            builder.Property(x => x.FailedAttempts)
                .IsRequired();

            builder.Property(x => x.LockoutEndUtc);

            builder.Property(x => x.SecurityStamp)
                .HasMaxLength(64)
                .IsRequired();

            builder.Property(x => x.ConcurrencyStamp)
                .HasMaxLength(64)
                .IsRequired();

            builder.Property(x => x.CreatedAtUtc)
                .IsRequired();

            builder.Property(x => x.UpdatedAtUtc)
                .IsRequired();

            builder.HasMany(typeof(UserRole), "_roles")
                .WithOne()
                .HasForeignKey(nameof(UserRole.UserId))
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(typeof(UserLoginMethod), "_loginMethods")
                .WithOne()
                .HasForeignKey(nameof(UserLoginMethod.UserId))
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(typeof(UserPasswordHistory), "_passwordHistories")
                .WithOne()
                .HasForeignKey(nameof(UserPasswordHistory.UserId))
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(typeof(UserMFADevice), "_mfaDevices")
                .WithOne()
                .HasForeignKey(nameof(UserMFADevice.UserId))
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation("_roles")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.Navigation("_loginMethods")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.Navigation("_passwordHistories")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.Navigation("_mfaDevices")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.HasIndex(x => x.TenantId);
            builder.HasIndex(x => new { x.TenantId, x.Email })
                .IsUnique();

            builder.HasIndex(x => new { x.TenantId, x.MobileNumber })
                .IsUnique();

            builder.HasIndex(x => new { x.TenantId, x.NationalCode })
                .IsUnique();
        }
    }
}

