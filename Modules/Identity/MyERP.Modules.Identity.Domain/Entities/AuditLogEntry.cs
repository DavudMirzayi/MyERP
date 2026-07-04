using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Domain.Entities
{

    public sealed class AuditLogEntry : Entity<Guid>
    {
        /// <summary>
        /// شناسه مستأجر.
        /// 
        /// در سیستم‌های Multi-Tenant مشخص می‌کند این رخداد مربوط به کدام Tenant است.
        /// 
        /// در بعضی رخدادها ممکن است Tenant هنوز مشخص نباشد.
        /// مثلا:
        /// - تلاش برای ورود با Tenant نامعتبر
        /// - درخواست قبل از Resolve شدن Tenant
        /// </summary>
        public TenantId? TenantId { get; private set; }

        /// <summary>
        /// شناسه کاربر مرتبط با رخداد.
        /// 
        /// ممکن است null باشد.
        /// مثلا:
        /// - LoginFailed برای کاربری که پیدا نشده
        /// - Register قبل از ساخته شدن User
        /// - خطاهای مربوط به Tenant Resolution
        /// </summary>
        public UserId? UserId { get; private set; }

        /// <summary>
        /// نوع رخداد.
        /// 
        /// مقدار این فیلد بهتر است از کلاس ثابت IdentityAuditEvents خوانده شود
        /// تا از Magic String جلوگیری شود.
        /// 
        /// مثال:
        /// - UserRegistered
        /// - LoginSucceeded
        /// - LoginFailed
        /// - LogoutSucceeded
        /// - RefreshTokenRotated
        /// - RefreshTokenReuseDetected
        /// - PasswordChanged
        /// - AccountLocked
        /// </summary>
        public string EventType { get; private set; } = null!;

        /// <summary>
        /// دسته‌بندی رخداد.
        /// 
        /// این فیلد کمک می‌کند رخدادها را راحت‌تر فیلتر و تحلیل کنیم.
        /// 
        /// مثال:
        /// - Authentication
        /// - Authorization
        /// - UserManagement
        /// - Token
        /// - Password
        /// - Security
        /// - Tenant
        /// </summary>
        public string Category { get; private set; } = null!;

        /// <summary>
        /// توضیح قابل خواندن برای انسان.
        /// 
        /// این متن برای مشاهده در پنل ادمین، گزارش‌ها و لاگ‌های امنیتی مفید است.
        /// 
        /// مثال:
        /// "User logged in successfully."
        /// "Login failed due to invalid credentials."
        /// </summary>
        public string Description { get; private set; } = null!;

        /// <summary>
        /// زمان وقوع رخداد بر اساس UTC.
        /// 
        /// در Audit همیشه باید از UTC استفاده شود تا در سیستم‌های چند منطقه زمانی
        /// خطا و ابهام ایجاد نشود.
        /// </summary>
        public DateTime OccurredAtUtc { get; private set; }

        /// <summary>
        /// مشخص می‌کند عملیات موفق بوده یا ناموفق.
        /// 
        /// مثال:
        /// LoginSucceeded => true
        /// LoginFailed => false
        /// RefreshTokenReuseDetected => false
        /// PasswordChanged => true
        /// </summary>
        public bool IsSuccess { get; private set; }

        /// <summary>
        /// کد خطا در صورت ناموفق بودن رخداد.
        /// 
        /// مقدار این فیلد بهتر است از IdentityErrors گرفته شود.
        /// 
        /// مثال:
        /// - Identity.Authentication.InvalidCredentials
        /// - Identity.Authentication.AccountLocked
        /// - Identity.Token.ReuseDetected
        /// 
        /// اگر رخداد موفق باشد، معمولاً null است.
        /// </summary>
        public string? ErrorCode { get; private set; }

        /// <summary>
        /// آدرس IP درخواست.
        /// 
        /// برای تحلیل امنیتی بسیار مهم است.
        /// 
        /// مثال کاربرد:
        /// - تشخیص حملات Brute Force
        /// - تشخیص ورود از موقعیت‌های مشکوک
        /// - تحلیل رفتار کاربر
        /// </summary>
        public string? IpAddress { get; private set; }

        /// <summary>
        /// User-Agent درخواست.
        /// 
        /// شامل اطلاعاتی مثل مرورگر، سیستم‌عامل یا نوع کلاینت.
        /// 
        /// مثال:
        /// Mozilla/5.0 ...
        /// </summary>
        public string? UserAgent { get; private set; }

        /// <summary>
        /// شناسه دستگاه.
        /// 
        /// اگر سیستم شما Device Tracking دارد، این فیلد کمک می‌کند رخدادها
        /// به یک دستگاه خاص متصل شوند.
        /// 
        /// مثال:
        /// - device_abc_123
        /// - شناسه تولیدشده برای مرورگر یا موبایل کاربر
        /// </summary>
        public string? DeviceId { get; private set; }

        /// <summary>
        /// شناسه نشست یا Session.
        /// 
        /// این فیلد برای اتصال چند رخداد به یک نشست کاربر کاربرد دارد.
        /// 
        /// مثال:
        /// - LoginSucceeded
        /// - RefreshTokenRotated
        /// - LogoutSucceeded
        /// 
        /// همه می‌توانند یک SessionId مشترک داشته باشند.
        /// </summary>
        public string? SessionId { get; private set; }

        /// <summary>
        /// شناسه Correlation برای ردیابی یک Request در کل سیستم.
        /// 
        /// این فیلد در معماری ماژولار و Microservice بسیار مهم است.
        /// 
        /// مثال:
        /// یک درخواست از API Gateway وارد می‌شود و چند ماژول را درگیر می‌کند.
        /// CorrelationId کمک می‌کند تمام لاگ‌های مربوط به آن درخواست کنار هم دیده شوند.
        /// </summary>
        public string? CorrelationId { get; private set; }

        /// <summary>
        /// منبع رخداد.
        /// 
        /// مشخص می‌کند رخداد از کجا ایجاد شده است.
        /// 
        /// مثال:
        /// - Web
        /// - Mobile
        /// - Api
        /// - BackgroundJob
        /// - System
        /// - AdminPanel
        /// </summary>
        public string? Source { get; private set; }

        /// <summary>
        /// سطح اهمیت رخداد.
        /// 
        /// برای مانیتورینگ امنیتی و Alerting کاربرد دارد.
        /// 
        /// مثال:
        /// - Information
        /// - Warning
        /// - Error
        /// - Critical
        /// 
        /// مثال:
        /// LoginSucceeded => Information
        /// LoginFailed => Warning
        /// RefreshTokenReuseDetected => Critical
        /// AccountLocked => Warning
        /// </summary>
        public string Severity { get; private set; } = null!;

        /// <summary>
        /// داده‌های اضافی مربوط به رخداد به صورت JSON.
        /// 
        /// این فیلد برای اطلاعاتی استفاده می‌شود که ساختار ثابت ندارند.
        /// 
        /// مثال:
        /// {
        ///   "LoginIdentifier": "user@example.com",
        ///   "LoginIdentifierType": "Email",
        ///   "FailureReason": "InvalidPassword"
        /// }
        /// 
        /// نکته امنیتی:
        /// هرگز اطلاعات حساس مثل Password، RefreshToken خام، AccessToken یا کدهای MFA
        /// نباید داخل این فیلد ذخیره شوند.
        /// </summary>
        public string? MetadataJson { get; private set; }

        /// <summary>
        /// سازنده اصلی برای ایجاد AuditLogEntry.
        /// 
        /// بهتر است در کدهای بیرونی به جای استفاده مستقیم از constructor،
        /// از Factory Method یعنی Create استفاده شود.
        /// 
        /// اما این constructor را می‌توان private کرد اگر فقط Factory Method استفاده شود.
        /// </summary>
        private AuditLogEntry(
            Guid id,
            TenantId? tenantId,
            UserId? userId,
            string eventType,
            string category,
            string description,
            bool isSuccess,
            string severity,
            string? errorCode,
            string? ipAddress,
            string? userAgent,
            string? deviceId,
            string? sessionId,
            string? correlationId,
            string? source,
            string? metadataJson) : base(id)
        {
            TenantId = tenantId;
            UserId = userId;

            EventType = string.IsNullOrWhiteSpace(eventType) ? throw new ArgumentException("Event type cannot be empty.", nameof(eventType)) : eventType.Trim();

            Category = string.IsNullOrWhiteSpace(category) ? throw new ArgumentException("Category cannot be empty.", nameof(category)) : category.Trim();

            Description = string.IsNullOrWhiteSpace(description) ? throw new ArgumentException("Description cannot be empty.", nameof(description)) : description.Trim();

            Severity = string.IsNullOrWhiteSpace(severity) ? throw new ArgumentException("Severity cannot be empty.", nameof(severity)) : severity.Trim();

            IsSuccess = isSuccess;
            ErrorCode = string.IsNullOrWhiteSpace(errorCode) ? null : errorCode.Trim();
            IpAddress = string.IsNullOrWhiteSpace(ipAddress) ? null : ipAddress.Trim();
            UserAgent = string.IsNullOrWhiteSpace(userAgent) ? null : userAgent.Trim();
            DeviceId = string.IsNullOrWhiteSpace(deviceId) ? null : deviceId.Trim();
            SessionId = string.IsNullOrWhiteSpace(sessionId) ? null : sessionId.Trim();
            CorrelationId = string.IsNullOrWhiteSpace(correlationId) ? null : correlationId.Trim();
            Source = string.IsNullOrWhiteSpace(source) ? null : source.Trim();
            MetadataJson = string.IsNullOrWhiteSpace(metadataJson) ? null : metadataJson.Trim();

            OccurredAtUtc = DateTime.UtcNow;
        }

        /// <summary>
        /// Factory Method برای ایجاد رکورد Audit.
        /// 
        /// استفاده از این متد باعث می‌شود منطق ایجاد AuditLogEntry در یک نقطه متمرکز باشد.
        /// </summary>
        public static AuditLogEntry Create(
            TenantId? tenantId,
            UserId? userId,
            string eventType,
            string category,
            string description,
            bool isSuccess,
            string severity,
            string? errorCode = null,
            string? ipAddress = null,
            string? userAgent = null,
            string? deviceId = null,
            string? sessionId = null,
            string? correlationId = null,
            string? source = null,
            string? metadataJson = null)
        {
            return new AuditLogEntry(
                id: Guid.NewGuid(),
                tenantId: tenantId,
                userId: userId,
                eventType: eventType,
                category: category,
                description: description,
                isSuccess: isSuccess,
                severity: severity,
                errorCode: errorCode,
                ipAddress: ipAddress,
                userAgent: userAgent,
                deviceId: deviceId,
                sessionId: sessionId,
                correlationId: correlationId,
                source: source,
                metadataJson: metadataJson);
        }

        /// <summary>
        /// Factory Method برای ایجاد رخداد موفق.
        /// 
        /// این متد باعث خواناتر شدن کدهای Handler می‌شود.
        /// </summary>
        public static AuditLogEntry Success(
            TenantId? tenantId,
            UserId? userId,
            string eventType,
            string category,
            string description,
            string? ipAddress = null,
            string? userAgent = null,
            string? deviceId = null,
            string? sessionId = null,
            string? correlationId = null,
            string? source = null,
            string? metadataJson = null)
        {
            return Create(
                tenantId: tenantId,
                userId: userId,
                eventType: eventType,
                category: category,
                description: description,
                isSuccess: true,
                severity: "Information",
                errorCode: null,
                ipAddress: ipAddress,
                userAgent: userAgent,
                deviceId: deviceId,
                sessionId: sessionId,
                correlationId: correlationId,
                source: source,
                metadataJson: metadataJson);
        }

        /// <summary>
        /// Factory Method برای ایجاد رخداد ناموفق.
        /// 
        /// این متد برای رخدادهایی مثل LoginFailed یا TokenReuseDetected مناسب است.
        /// </summary>
        public static AuditLogEntry Failure(
            TenantId? tenantId,
            UserId? userId,
            string eventType,
            string category,
            string description,
            string errorCode,
            string severity = "Warning",
            string? ipAddress = null,
            string? userAgent = null,
            string? deviceId = null,
            string? sessionId = null,
            string? correlationId = null,
            string? source = null,
            string? metadataJson = null)
        {
            if (string.IsNullOrWhiteSpace(errorCode))
                throw new ArgumentException("Error code is required for failed audit events.", nameof(errorCode));

            return Create(
                tenantId: tenantId,
                userId: userId,
                eventType: eventType,
                category: category,
                description: description,
                isSuccess: false,
                severity: severity,
                errorCode: errorCode,
                ipAddress: ipAddress,
                userAgent: userAgent,
                deviceId: deviceId,
                sessionId: sessionId,
                correlationId: correlationId,
                source: source,
                metadataJson: metadataJson);
        }

        /// <summary>
        /// سازنده بدون پارامتر برای EF Core.
        /// 
        /// این سازنده نباید در کدهای Application یا Domain استفاده شود.
        /// </summary>
        private AuditLogEntry()
        {
        }
        
    }


}


/// <summary>
/// رکورد حسابرسی برای ثبت رخدادهای مهم امنیتی و سیستمی در ماژول Identity.
/// 
/// این Entity برای ثبت رخدادهایی مثل موارد زیر استفاده می‌شود:
/// 
/// - ثبت‌نام کاربر
/// - ورود موفق
/// - ورود ناموفق
/// - خروج کاربر
/// - قفل شدن حساب
/// - تغییر رمز عبور
/// - تغییر ایمیل یا موبایل
/// - ایجاد یا ابطال RefreshToken
/// - تشخیص استفاده مجدد از RefreshToken
/// - اختصاص نقش به کاربر
/// - حذف نقش از کاربر
/// 
/// هدف اصلی این Entity:
/// 
/// - ایجاد Audit Trail قابل اعتماد
/// - کمک به بررسی رخدادهای امنیتی
/// - پشتیبانی از Compliance
/// - کمک به Debugging
/// - فراهم کردن داده برای Security Monitoring
/// 
/// نکته مهم:
/// AuditLogEntry نباید بعد از ایجاد، قابل ویرایش باشد.
/// چون رکورد Audit باید مانند یک سند تاریخی رفتار کند.
/// </summary>