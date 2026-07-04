using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyERP.Modules.Identity.Domain.Entities;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Infrastructure.Persistence.Configurations
{

    public sealed class AuditLogEntryConfiguration : IEntityTypeConfiguration<AuditLogEntry>
    {
        public void Configure(EntityTypeBuilder<AuditLogEntry> builder)
        {
            builder.ToTable("AuditLogs");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.TenantId)
                .HasConversion<Guid?>(id => id == null ? null : id.Value, value => value == null ? null : TenantId.Create(value.Value));

            builder.Property(x => x.UserId)
                .HasConversion<Guid?>(id => id == null ? null : id.Value, value => value == null ? null : UserId.Create(value.Value));

            builder.Property(x => x.EventType)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Category)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Description)
                .HasMaxLength(1000)
                .IsRequired();

            builder.Property(x => x.ErrorCode)
                .HasMaxLength(100);

            builder.Property(x => x.IpAddress)
                .HasMaxLength(50);

            builder.Property(x => x.UserAgent)
                .HasMaxLength(500);

            builder.Property(x => x.DeviceId)
                .HasMaxLength(100);

            builder.Property(x => x.SessionId)
                .HasMaxLength(100);

            builder.Property(x => x.CorrelationId)
                .HasMaxLength(100);

            builder.Property(x => x.Source)
                .HasMaxLength(100);

            builder.Property(x => x.Severity)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.MetadataJson)
                .HasColumnType("nvarchar(max)");

            builder.HasIndex(x => x.TenantId);
            builder.HasIndex(x => x.UserId);
            builder.HasIndex(x => x.EventType);
            builder.HasIndex(x => x.OccurredAtUtc);
            builder.HasIndex(x => new { x.TenantId, x.OccurredAtUtc });
        }
    }


    //public sealed class AuditLogEntryConfiguration : IEntityTypeConfiguration<AuditLogEntry>
    //{
    //    public void Configure(EntityTypeBuilder<AuditLogEntry> builder)
    //    {
    //        builder.ToTable("AuditLogs");

    //        builder.HasKey(x => x.Id);

    //        builder.Property(x => x.TenantId)
    //            .HasConversion(
    //                id => id.Value,
    //                value => TenantId.Create(value));

    //        builder.Property(x => x.UserId)
    //            .HasConversion(
    //                id => id.Value,
    //                value => UserId.Create(value));

    //        builder.Property(x => x.EventType)
    //            .HasMaxLength(100)
    //            .IsRequired();

    //        builder.Property(x => x.Category)
    //            .HasMaxLength(100);

    //        builder.Property(x => x.Description)
    //            .HasMaxLength(1000);

    //        builder.Property(x => x.IpAddress)
    //            .HasMaxLength(50);

    //        builder.Property(x => x.UserAgent)
    //            .HasMaxLength(500);

    //        builder.Property(x => x.MetadataJson)
    //            .HasColumnType("nvarchar(max)");
    //    }
    //}
}
