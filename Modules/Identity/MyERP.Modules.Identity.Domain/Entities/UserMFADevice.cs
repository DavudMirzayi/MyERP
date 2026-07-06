using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Domain.Entities
{
    /// <summary>
    /// دستگاه احراز هویت دو مرحله‌ای (MFA) کاربر
    /// می‌تواند TOTP (Google Authenticator)، WebAuthn (YubiKey)، یا SMS باشد
    /// </summary>
    public sealed class UserMFADevice : Entity<Guid>
    {
        public UserId UserId { get; private set; }

        /// <summary>
        /// نام دستگاه (مثلاً "iPhone 13", "YubiKey 5")
        /// </summary>
        public string DeviceName { get; private set; }

        /// <summary>
        /// کلید یا Secret مربوط به دستگاه (هش شده یا رمزنگاری شده)
        /// برای TOTP: Secret Key
        /// برای WebAuthn: Credential ID
        /// </summary>
        public string SecretOrKey { get; private set; }

        /// <summary>
        /// نوع دستگاه: TOTP, WebAuthn, SMS
        /// </summary>
        public string DeviceType { get; private set; }

        /// <summary>
        /// آیا این دستگاه فعال است
        /// </summary>
        public bool IsActive { get; private set; }

        /// <summary>
        /// تاریخ ثبت دستگاه
        /// </summary>
        public DateTime CreatedAtUtc { get; private set; }

        /// <summary>
        /// آخرین باری که از این دستگاه استفاده شد
        /// </summary>
        public DateTime? LastUsedAtUtc { get; private set; }

        /// <summary>
        /// سازنده داخلی برای ساخت توسط Aggregate Root
        /// </summary>
        internal UserMFADevice(
            UserId userId,
            string deviceName,
            string secretOrKey,
            string deviceType)
        {
            Id = Guid.NewGuid();
            UserId = userId;
            DeviceName = deviceName;
            SecretOrKey = secretOrKey;
            DeviceType = deviceType;
            IsActive = true;
            CreatedAtUtc = DateTime.UtcNow;
        }

        /// <summary>
        /// استفاده از دستگاه برای تأیید هویت
        /// </summary>
        internal void MarkAsUsed()
        {
            LastUsedAtUtc = DateTime.UtcNow;
        }

        /// <summary>
        /// غیرفعال کردن دستگاه
        /// </summary>
        internal void Deactivate()
        {
            IsActive = false;
        }

        /// <summary>
        /// فعال کردن مجدد دستگاه
        /// </summary>
        internal void Activate()
        {
            IsActive = true;
        }

        // سازنده خالی برای EF Core
        private UserMFADevice() { }
    }

}


///// <summary>
///// یک دستگاه MFA (مانند Authenticator App یا کلید امنیتی) مرتبط با کاربر.
///// </summary>
//public sealed class UserMFADevice : Entity<Guid>
//{
//    /// <summary>شناسه یکتای دستگاه</summary>
//    public Guid Id { get; private set; }

//    /// <summary>شناسه کاربر مالک</summary>
//    public UserId UserId { get; private set; }

//    /// <summary>نام توصیفی دستگاه</summary>
//    public string DeviceName { get; private set; }

//    /// <summary>کلید رمزنگاری‌شده یا Secret (برای TOTP)</summary>
//    public string SecretOrKey { get; private set; }

//    /// <summary>نوع دستگاه: "Totp", "WebAuthn", ...</summary>
//    public string DeviceType { get; private set; }

//    /// <summary>تاریخ ایجاد</summary>
//    public DateTime CreatedAtUtc { get; private set; }

//    // سازنده internal
//    internal UserMFADevice(UserId userId, string deviceName, string secretOrKey, string deviceType)
//    {
//        Id = Guid.NewGuid();
//        UserId = userId ?? throw new ArgumentNullException(nameof(userId));
//        DeviceName = string.IsNullOrWhiteSpace(deviceName) ? throw new ArgumentException("Device name required.") : deviceName;
//        SecretOrKey = string.IsNullOrWhiteSpace(secretOrKey) ? throw new ArgumentException("Secret required.") : secretOrKey;
//        DeviceType = string.IsNullOrWhiteSpace(deviceType) ? throw new ArgumentException("Device type required.") : deviceType;
//        CreatedAtUtc = DateTime.UtcNow;
//    }

//    // سازنده بدون پارامتر برای EF Core
//    private UserMFADevice() { }
//}
