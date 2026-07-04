using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyERP.Modules.Identity.Domain.Entities;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Infrastructure.Persistence.Configurations
{
    namespace MyERP.Modules.Identity.Infrastructure.Persistence.Configurations
    {
        public sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
        {
            public void Configure(EntityTypeBuilder<Role> builder)
            {
                builder.ToTable("Roles");

                builder.HasKey(x => x.Id);

                builder.Property(x => x.Id)
                    .HasConversion(
                        id => id.Value,
                        value => RoleId.Create(value));

                builder.Property(x => x.Name)
                    .HasMaxLength(100)
                    .IsRequired();

                builder.Property(x => x.Description)
                    .HasMaxLength(500);

                builder.OwnsMany<Permission>("_permissions", permissionBuilder =>
                {
                    permissionBuilder.ToTable("RolePermissions");

                    permissionBuilder.WithOwner()
                        .HasForeignKey("RoleId");

                    permissionBuilder.Property<Guid>("Id");

                    permissionBuilder.HasKey("Id");

                    permissionBuilder.Property(x => x.Group)
                        .HasMaxLength(100)
                        .IsRequired();

                    permissionBuilder.Property(x => x.Resource)
                        .HasMaxLength(100)
                        .IsRequired();

                    permissionBuilder.Property(x => x.Action)
                        .HasMaxLength(100)
                        .IsRequired();

                    permissionBuilder.HasIndex("RoleId", nameof(Permission.Group), nameof(Permission.Resource), nameof(Permission.Action))
                        .IsUnique();
                });

                builder.Navigation(x => x.Permissions)
                    .UsePropertyAccessMode(PropertyAccessMode.Field);

                builder.HasIndex(x => x.Name)
                    .IsUnique();
            }
        }
    }


}
