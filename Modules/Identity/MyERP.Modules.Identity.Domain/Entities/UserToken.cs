using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Domain.Entities
{

    public sealed class UserToken : Entity<Guid>
    {
        public UserId UserId { get; private set; }

        /// <summary>
        /// نوع توکن
        /// مانند:
        /// RefreshToken
        /// EmailConfirmation
        /// PasswordReset
        /// </summary>
        public string TokenType { get; private set; }   // "RefreshToken" | "EmailConfirmation" | "PasswordReset" | "TotpSecret"

        /// <summary>
        /// Hash توکن
        /// 
        /// توکن واقعی هرگز ذخیره نمی‌شود.
        /// فقط Hash آن در دیتابیس نگهداری می‌شود.
        /// </summary>
        public string TokenHash { get; private set; } = default!;

        /// <summary>
        /// زمان ایجاد توکن
        /// </summary>
        public DateTime CreatedAtUtc { get; private set; }

        /// <summary>
        /// زمان انقضا
        /// </summary>
        public DateTime ExpiresAtUtc { get; private set; }

        /// <summary>
        /// زمان Revocation
        /// اگر مقدار داشته باشد یعنی توکن باطل شده است
        /// </summary>
        public DateTime? RevokedAtUtc { get; private set; }

        /// <summary>
        /// دلیل Revocation
        /// مثال:
        /// Logout
        /// PasswordChanged
        /// SecurityEvent
        /// </summary>
        public string? RevocationReason { get; private set; }

        /// <summary>
        /// در صورت Token Rotation
        /// شناسه توکن جدیدی که جایگزین شده
        /// </summary>
        public Guid? ReplacedByTokenId { get; private set; }

        /// <summary>
        /// شناسه دستگاه
        /// برای مدیریت session ها
        /// </summary>
        public string? DeviceId { get; private set; }

        /// <summary>
        /// نام دستگاه
        /// مثال:
        /// Chrome / Windows
        /// iPhone
        /// </summary>
        public string? DeviceName { get; private set; }

        /// <summary>
        /// آدرس IP که توکن با آن ایجاد شده
        /// </summary>
        public string? IpAddress { get; private set; }

        /// <summary>
        /// UserAgent مرورگر
        /// برای تشخیص device
        /// </summary>
        public string? UserAgent { get; private set; }
    
        public string? ReplacedByTokenHash { get; private set; }

        public string? SessionId { get; private set; }

        /// <summary>
        /// مشخص می‌کند توکن منقضی شده یا نه
        /// </summary>
        public bool IsExpired =>
            DateTime.UtcNow >= ExpiresAtUtc;

        /// <summary>
        /// مشخص می‌کند توکن Revoked شده است یا نه
        /// </summary>
        public bool IsRevoked => RevokedAtUtc.HasValue;

        /// <summary>
        /// مشخص می‌کند توکن هنوز معتبر است
        /// </summary>
        public bool IsActive => !IsExpired && !IsRevoked;

        public User User { get; private set; } = null!;
        //public Role Role { get; private set; } = null!;
        #region Ctor

        private UserToken() { } // EF

        #endregion


        /// <summary>
        /// ایجاد یک RefreshToken جدید
        /// </summary>
        public static UserToken Create(UserId userId, string tokenType, string tokenHash, DateTime expiresAtUtc, string? deviceId, string? deviceName, string? ipAddress, string? userAgent, string? sessionId)
        {
            return new UserToken
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                TokenType = tokenType,
                TokenHash = tokenHash,
                CreatedAtUtc = DateTime.UtcNow,
                ExpiresAtUtc = expiresAtUtc,
                DeviceId = deviceId,
                DeviceName = deviceName,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                SessionId= sessionId

            };
        }

        /// <summary>
        /// باطل کردن توکن
        /// </summary>
        public void Revoke(string reason)
        {
            if (IsRevoked)
                return;

            RevokedAtUtc = DateTime.UtcNow;
            RevocationReason = reason;
        }

        /// <summary>
        /// در زمان RefreshToken Rotation
        /// توکن فعلی باطل شده و توکن جدید جایگزین می‌شود
        /// </summary>
        public void ReplaceBy(Guid newTokenId)
        {
            if (IsRevoked)
                throw new InvalidOperationException("Token is already revoked.");

            RevokedAtUtc = DateTime.UtcNow;
            RevocationReason = "Replaced by new refresh token.";
            ReplacedByTokenId = newTokenId;
        }

        // این کاملتر است
        public void ReplaceBy(Guid newTokenId, string? newTokenHash = null)
        {
            if (IsRevoked)
                throw new InvalidOperationException("Token is already revoked.");

            RevokedAtUtc = DateTime.UtcNow;
            RevocationReason = "Replaced by new refresh token.";
            ReplacedByTokenId = newTokenId;
            ReplacedByTokenHash = newTokenHash;
        }



    }
}

/// <summary>
/// نماینده یک توکن امنیتی مرتبط با کاربر است.
/// 
/// این موجودیت برای مدیریت RefreshToken ها استفاده می‌شود.
///
/// قابلیت‌هایی که این مدل فراهم می‌کند:
///
/// - ذخیره RefreshToken به صورت Hash شده
/// - امکان Token Rotation
/// - امکان Revocation
/// - امکان تشخیص Token Reuse Attack
/// - امکان ردیابی دستگاه (Device Tracking)
/// - امکان Logout از همه دستگاه‌ها
///
/// نکته امنیتی:
/// هرگز RefreshToken خام در دیتابیس ذخیره نمی‌شود.
/// فقط Hash آن نگهداری می‌شود.
/// </summary>
/// 

