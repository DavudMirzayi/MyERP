using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.Modules.Identity.Domain.Enums;
using MyERP.Modules.Identity.Domain.Rules;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Domain.Entities
{

    public sealed class UserToken : Entity<Guid>
    {
        #region Properties
        public UserId UserId { get; private set; }
        public UserTokenType TokenType { get; private set; }
        public string TokenHash { get; private set; } = default!;
        public DateTime CreatedAtUtc { get; private set; }
        public DateTime ExpiresAtUtc { get; private set; }
        public DateTime? RevokedAtUtc { get; private set; }
        public string? RevocationReason { get; private set; }
        public Guid? ReplacedByTokenId { get; private set; }
        public string? ReplacedByTokenHash { get; private set; }
        public string? DeviceId { get; private set; }
        public string? DeviceName { get; private set; }
        public string? IpAddress { get; private set; }
        public string? UserAgent { get; private set; }
        public string? SessionId { get; private set; }
        public User User { get; private set; } = null!;
        #endregion

        #region Ctor

        private UserToken() { }

        private UserToken(Guid id, UserId userId, UserTokenType tokenType, string tokenHash, DateTime createdAtUtc, DateTime expiresAtUtc,
                            string? deviceId, string? deviceName, string? ipAddress, string? userAgent, string? sessionId) : base(id)
                                {
                                    UserId = userId ?? throw new ArgumentNullException(nameof(userId));
                                    TokenType = tokenType; 
                                    TokenHash = !string.IsNullOrWhiteSpace(tokenHash) ? tokenHash : throw new ArgumentException("Token hash is required.", nameof(tokenHash));
                                    CreatedAtUtc = createdAtUtc;
                                    ExpiresAtUtc = expiresAtUtc;
                                    DeviceId = deviceId;
                                    DeviceName = deviceName;
                                    IpAddress = ipAddress;
                                    UserAgent = userAgent;
                                    SessionId = sessionId;
                                }

        #endregion

        public static UserToken Create(UserId userId, UserTokenType tokenType, string tokenHash, DateTime nowUtc, DateTime expiresAtUtc, string? deviceId = null, string? deviceName = null,
                                         string? ipAddress = null, string? userAgent = null, string? sessionId = null)
        {
           // CheckRule(new TokenExpirationMustBeInFutureRule(expiresAtUtc, nowUtc));

            return new UserToken(
                id: Guid.NewGuid(),
                userId: userId,
                tokenType: tokenType,
                tokenHash: tokenHash,
                createdAtUtc: nowUtc,
                expiresAtUtc: expiresAtUtc,
                deviceId: deviceId,
                deviceName: deviceName,
                ipAddress: ipAddress,
                userAgent: userAgent,
                sessionId: sessionId);
        }

        public bool IsExpired(DateTime nowUtc)
        {
            return nowUtc >= ExpiresAtUtc;
        }

        public bool IsRevoked()
        {
            return RevokedAtUtc.HasValue;
        }

        public bool IsActive(DateTime nowUtc)
        {
            return !IsExpired(nowUtc) && !IsRevoked();
        }

        public void Revoke(string reason, DateTime nowUtc)
        {
            if (IsRevoked())
                return;

            CheckRule(new TokenRevocationReasonIsRequiredRule(reason));

            RevokedAtUtc = nowUtc;
            RevocationReason = reason;
        }

        public void ReplaceBy(Guid replacementTokenId, string? replacementTokenHash, DateTime nowUtc)
        {
            CheckRule(new TokenCannotBeReplacedWhenRevokedRule(IsRevoked()));

            RevokedAtUtc = nowUtc;
            RevocationReason = "Replaced by new refresh token.";
            ReplacedByTokenId = replacementTokenId;
            ReplacedByTokenHash = replacementTokenHash;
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

