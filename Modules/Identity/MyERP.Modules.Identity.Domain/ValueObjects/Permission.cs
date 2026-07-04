using MyERP.BuildingBlocks.Domain.Primitives;

namespace MyERP.Modules.Identity.Domain.ValueObjects
{

    /// <summary>
    /// نشان‌دهندهٔ یک مجوز/دسترسی در سیستم. Permissionها دانه‌های غیرقابل‌تغییر (immutable) هستند
    /// و به‌کمک گروه، منبع و اکشن هویت‌گذاری می‌شوند.
    /// </summary>
    public sealed class Permission : ValueObject
    {
        /// <summary>
        /// گروه مجوز (مانند "Inventory", "HR", "Finance")
        /// </summary>
        public string Group { get; }

        /// <summary>
        /// منبع هدف (مانند "Stock", "Order", "Employee")
        /// </summary>
        public string Resource { get; }

        /// <summary>
        /// اکشن مجاز (Create, Read, Update, Delete, Approve, ...)
        /// </summary>
        public string Action { get; }

        /// <summary>
        /// نام کامل مجوز به‌صورت استاندارد: group.resource.action
        /// </summary>
        public string FullName => $"{Group}.{Resource}.{Action}".ToLowerInvariant();

        public Permission(string group, string resource, string action)
        {
            if (string.IsNullOrWhiteSpace(group))
                throw new ArgumentException("Group cannot be empty.", nameof(group));
            if (string.IsNullOrWhiteSpace(resource))
                throw new ArgumentException("Resource cannot be empty.", nameof(resource));
            if (string.IsNullOrWhiteSpace(action))
                throw new ArgumentException("Action cannot be empty.", nameof(action));

            Group = group.Trim();
            Resource = resource.Trim();
            Action = action.Trim();
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Group.ToLowerInvariant();
            yield return Resource.ToLowerInvariant();
            yield return Action.ToLowerInvariant();
        }

        public override string ToString() => FullName;
    }

}
