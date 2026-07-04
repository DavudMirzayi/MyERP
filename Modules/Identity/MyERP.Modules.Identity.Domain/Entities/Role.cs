using MyERP.BuildingBlocks.Domain.Guards;
using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Domain.Entities
{

    /// <summary>
    /// Role Aggregate: یک نقش سراسری شامل مجموعه‌ای از مجوزها (Permission).
    /// </summary>
    public sealed class Role : AggregateRoot<RoleId>
    {

        /// <summary>نام یکتای نقش</summary>
        public string Name { get; private set; }

        /// <summary>توضیحات (اختیاری)</summary>
        public string? Description { get; private set; }

        /// <summary>مجموعه مجوزهای این نقش</summary>
        public IReadOnlyCollection<Permission> Permissions => _permissions.AsReadOnly();
        private readonly List<Permission> _permissions = new();
        //private readonly List<string> _permissions = new();
 

        #region Ctor
        private Role() { } // EF

        public Role(RoleId id, string name, string? description = null) : base(id)
        {
            SetName(name);
            Description = description;
        }

        #endregion


        /// <summary>تغییر نام نقش</summary>
        public void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Role name cannot be empty.", nameof(name));
            Name = name.Trim().ToLowerInvariant();
        }


        public static Role Create(string name, string? description = null)
        {
            Guard.AgainstNullOrWhiteSpace(name, nameof(name));

            return new Role(RoleId.New(), name, description);
        }


        public void Update(string name, string description)
        {
            Name = name;
            Description = description;
            //UpdatedAtUtc = DateTime.UtcNow;
        }

        /// <summary>افزودن یک مجوز</summary>
        public void AddPermission(Permission permission)
        {
            if (!_permissions.Contains(permission))
                _permissions.Add(permission);
        }

        /// <summary>حذف یک مجوز</summary>
        public void RemovePermission(Permission permission)
        {
            _permissions.Remove(permission);
        }

        /// <summary>پاک‌سازی تمام مجوزها</summary>
        public void ClearPermissions()
        {
            _permissions.Clear();
        }
    }

}
