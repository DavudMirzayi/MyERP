using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Domain.Entities
{

    /// <summary>
    /// یک دستگاه MFA (مانند Authenticator App یا کلید امنیتی) مرتبط با کاربر.
    /// </summary>
    public sealed class UserMFADevice : Entity<Guid>
    {
        /// <summary>شناسه یکتای دستگاه</summary>
        public Guid Id { get; private set; }

        /// <summary>شناسه کاربر مالک</summary>
        public UserId UserId { get; private set; }

        /// <summary>نام توصیفی دستگاه</summary>
        public string DeviceName { get; private set; }

        /// <summary>کلید رمزنگاری‌شده یا Secret (برای TOTP)</summary>
        public string SecretOrKey { get; private set; }

        /// <summary>نوع دستگاه: "Totp", "WebAuthn", ...</summary>
        public string DeviceType { get; private set; }

        /// <summary>تاریخ ایجاد</summary>
        public DateTime CreatedAtUtc { get; private set; }

        // سازنده internal
        internal UserMFADevice(UserId userId, string deviceName, string secretOrKey, string deviceType)
        {
            Id = Guid.NewGuid();
            UserId = userId ?? throw new ArgumentNullException(nameof(userId));
            DeviceName = string.IsNullOrWhiteSpace(deviceName) ? throw new ArgumentException("Device name required.") : deviceName;
            SecretOrKey = string.IsNullOrWhiteSpace(secretOrKey) ? throw new ArgumentException("Secret required.") : secretOrKey;
            DeviceType = string.IsNullOrWhiteSpace(deviceType) ? throw new ArgumentException("Device type required.") : deviceType;
            CreatedAtUtc = DateTime.UtcNow;
        }

        // سازنده بدون پارامتر برای EF Core
        private UserMFADevice() { }
    }

}
