using MyERP.BuildingBlocks.Domain.Exceptions;
using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.BuildingBlocks.Domain.Rules;
using MyERP.Modules.Identity.Domain.Enums;
using MyERP.Modules.Identity.Domain.Events;
using MyERP.Modules.Identity.Domain.Rules;
using MyERP.Modules.Identity.Domain.ValueObjects;

/// <summary>
/// Aggregate Root برای کاربر.
/// ساخت کاربر فقط از طریق متد static Register امکان‌پذیر است.
/// تمام پارامترهای ورودی باید از قبل به Value Object تبدیل شده باشند.
/// این Aggregate مسئول تعریف invariant های خودش است، نه اعتبارسنجی فرمت ورودی.
/// </summary>
namespace MyERP.Modules.Identity.Domain.Entities
{
    public sealed class User : AggregateRoot<UserId>
    {
        private readonly List<UserLoginMethod> _loginMethods = new();
        private readonly List<UserPasswordHistory> _passwordHistories = new();
        private readonly List<UserRole> _roles = new();
        private readonly List<UserMFADevice> _mfaDevices = new();
        private readonly List<BranchId> _branches = new();

        #region  Properties 

        public TenantId TenantId { get; private set; }
        public Email Email { get; private set; }
        public FullName FullName { get; private set; }
        public string FirstName => FullName.FirstName;
        public string LastName => FullName.LastName;
        public UserName? UserName { get; private set; }
        public MobileNumber? MobileNumber { get; private set; }
        public NationalCode? NationalCode { get; private set; }
        public UserStatus Status { get; private set; }
        public bool EmailConfirmed { get; private set; }
        public bool MobileConfirmed { get; private set; }
        public DateTime CreatedAtUtc { get; private set; }
        public DateTime? LastLoginAtUtc { get; private set; }

        /// <summary>پرچم فعال بودن احراز هویت دو مرحله‌ای</summary>
        public bool MfaEnabled { get; private set; }

        /// <summary>تعداد دفعات ورود ناموفق متوالی</summary>
        public int FailedAttempts { get; private set; }

        /// <summary>تاریخ پایان قفل حساب (در صورت قفل موقت). مقدار null یعنی قفل نیست.</summary>
        public DateTime? LockoutEndUtc { get; private set; }

        /// <summary>شناسه امنیتی جهت ابطال نشست‌ها</summary>
        public string SecurityStamp { get; private set; }

        /// <summary>مهر همزمانی برای کنترل Concurrency</summary>
        public string ConcurrencyStamp { get; private set; }

        /// <summary>زمان آخرین به‌روزرسانی</summary>
        public DateTime UpdatedAtUtc { get; private set; }


        #region Read-only Collections

        public IReadOnlyCollection<UserLoginMethod> LoginMethods => _loginMethods.AsReadOnly();
        public IReadOnlyCollection<UserPasswordHistory> PasswordHistories => _passwordHistories.AsReadOnly();
        public IReadOnlyCollection<UserRole> Roles => _roles.AsReadOnly();
        public IReadOnlyCollection<UserMFADevice> MFADevices => _mfaDevices.AsReadOnly();
        public IReadOnlyCollection<BranchId> Branches => _branches.AsReadOnly();

        #endregion


        #endregion

        #region  Constructor

        private User() { }


        #endregion

        #region // ── Factory Method ────────────────────────────────

        /// <summary>
        /// تنها راه ساخت یک کاربر جدید.
        /// تمام ورودی‌ها باید Value Object های معتبر باشند.
        /// پس از ساخت، رویدا UserRegisteredDomainEvent منتشر می‌شود.
        /// </summary>
        public static User Register(TenantId tenantId, Email email, FullName fullName, UserName? userName = null, MobileNumber? mobileNumber = null, NationalCode? nationalCode = null)
        {
            var user = new User
            {
                Id = UserId.New(),
                TenantId = tenantId,
                Email = email,
                FullName = fullName,
                UserName = userName,
                MobileNumber = mobileNumber,
                NationalCode = nationalCode,
                Status = UserStatus.Inactive,
                EmailConfirmed = false,
                MobileConfirmed = false,
                MfaEnabled = false,
                FailedAttempts = 0,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString(),
                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow
            };

            user.RaiseDomainEvent(new UserRegisteredDomainEvent(UserId: user.Id, Email: user.Email, UserName: user.UserName, TenantId: user.TenantId, RegisteredAtUtc: user.CreatedAtUtc));

            return user;
        }

        public static User CreateByAdmin(TenantId tenantId, FullName fullName, Email email, UserName userName, MobileNumber mobileNumber, NationalCode? nationalCode = null)
        {
            var user = new User
            {
                Id = UserId.New(),
                TenantId = tenantId,
                Email = email,
                FullName = fullName,
                UserName = userName,
                MobileNumber = mobileNumber,
                NationalCode = nationalCode,
                Status = UserStatus.Inactive,
                EmailConfirmed = false,
                MobileConfirmed = false,
                MfaEnabled = false,
                FailedAttempts = 0,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString(),
                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow
            };

            //var user = new User(
            //    UserId.New(),
            //    tenantId,
            //    fullName,
            //    email,
            //    userName,
            //    MobileNumber,
            //    nationalCode,
            //    UserStatus.Active,
            //    emailConfirmed: false,
            //    MobileConfirmed: false);

            user.RaiseDomainEvent(new UserCreatedByAdminDomainEvent(user.Id, user.TenantId));
            return user;
        }

        // ── Domain Methods ────────────────────────────

        /// <summary>
        /// افزودن روش ورود به کاربر (مثلاً Password، Google، ..).
        /// </summary>


        public UserLoginMethod AddLoginMethod(AuthenticationMethodType type, string? providerIdentifier = null, string? passwordHash = null, bool isPrimary = false)
        {
            var method = new UserLoginMethod(Id, type, providerIdentifier, passwordHash, isPrimary);
            _loginMethods.Add(method);
            UpdatedAtUtc = DateTime.UtcNow;
            return method;
        }

        public void Update(UserName userName, Email email, FullName userFullName)
        {
            UserName = userName;
            Email = email;
            FullName = userFullName;
            UpdatedAtUtc = DateTime.UtcNow;
        }

        /// <summary>
        /// تأیید ایمیل کاربر و فعال کردن حساب.
        /// </summary>
        public void ConfirmEmail()
        {
            EmailConfirmed = true;

            // در صورت نیاز Status هم می‌تواند Active شود
            if (Status == UserStatus.Inactive)
                Status = UserStatus.Active;

            RaiseDomainEvent(new UserEmailConfirmedDomainEvent(UserId: Id, TenantId: TenantId, Email: Email, ConfirmedAtUtc: DateTime.UtcNow));
        }

        /// <summary>
        /// ثبت زمان آخرین ورود.
        /// </summary>
        public void RecordLogin(AuthenticationMethodType method, string ipAddress, string? userAgent = null)
        {
            LastLoginAtUtc = DateTime.UtcNow;

            RaiseDomainEvent(new UserLoggedInDomainEvent(
                UserId: Id,
                TenantId: TenantId,
                Method: method,
                IpAddress: ipAddress,
                UserAgent: userAgent,
                LoggedInAtUtc: LastLoginAtUtc.Value));
        }

        public void Delete()
        {
            Status = UserStatus.Deleted;
            UpdatedAtUtc = DateTime.UtcNow;
            // یا اگر منطق خاصی برای حذف دارید اینجا بنویسید
        }


        /// <summary>تأیید شماره موبایل کاربر</summary>
        public void ConfirmMobile()
        {
            if (MobileConfirmed) return;

            if (MobileNumber is null)
                throw new InvalidOperationException("Cannot confirm Mobile number when none is set."); // حذف Exception و جایگزینی با Rule

            MobileConfirmed = true;
            // اگر حساب Inactive بود و ایمیل هم تأیید شده، فعال شود (یا سیاست‌های دیگر)
            if (Status == UserStatus.Inactive && EmailConfirmed)
                Status = UserStatus.Active;
            UpdatedAtUtc = DateTime.UtcNow;
        }


        /// <summary>فعال‌سازی دستی حساب</summary>
        public void Activate()
        {
            if (Status != UserStatus.Inactive && Status != UserStatus.Locked && Status != UserStatus.Suspended)
                throw new InvalidOperationException("Cannot activate account in current status."); // حذف Exception و جایگزینی با Rule

            Status = UserStatus.Active;
            // آزاد کردن قفل
            LockoutEndUtc = null;
            FailedAttempts = 0;
            UpdatedAtUtc = DateTime.UtcNow;
        }


        /// <summary>تعلیق حساب</summary>
        public void Suspend(string reason)
        {
            Status = UserStatus.Suspended;
            UpdatedAtUtc = DateTime.UtcNow;
        }


        /// <summary>ضبط یک ورود ناموفق. در صورت عبور از حد مجاز، حساب را قفل می‌کند.</summary>
        public void LoginFailed(int maxAttempts, TimeSpan lockoutDuration)
        {
            if (Status == UserStatus.Locked)
                throw new InvalidOperationException("Account is already locked.");

            FailedAttempts++;

            if (FailedAttempts >= maxAttempts)
            {
                Status = UserStatus.Locked;
                LockoutEndUtc = DateTime.UtcNow.Add(lockoutDuration);
                //AddDomainEvent(new UserLockedOutEvent(Id.Value, LockoutEndUtc.Value));
            }
            UpdatedAtUtc = DateTime.UtcNow;

        }


        /// <summary>پس از ورود موفق، تلاش‌های ناموفق را ریست می‌کند. همچنین اگر قفل زمانی پایان یافته بود، باز می‌شود.</summary>
        public void LoginSucceeded()
        {
            // اگر زمان قفل تمام شده بود، حساب را فعال کن
            if (Status == UserStatus.Locked && LockoutEndUtc.HasValue && LockoutEndUtc.Value <= DateTime.UtcNow)
            {
                Status = UserStatus.Active;
                LockoutEndUtc = null;
            }

            FailedAttempts = 0;
            UpdatedAtUtc = DateTime.UtcNow;
        }


        /// <summary>باز کردن قفل حساب (توسط مدیر سیستم)</summary>
        public void Unlock()
        {
            if (Status != UserStatus.Locked)
                throw new InvalidOperationException("Account is not locked."); // حذف Exception و جایگزینی با Rule

            Status = UserStatus.Active;
            LockoutEndUtc = null;
            FailedAttempts = 0;
            UpdatedAtUtc = DateTime.UtcNow;
        }

        private void RotateSecurityStamp()
        {
            SecurityStamp = Guid.NewGuid().ToString();
            UpdatedAtUtc = DateTime.UtcNow;
        }

        public void AssignRole(RoleId roleId)
        {
            var alreadyAssigned = _roles.Any(x => x.RoleId == roleId);

            CheckRule(new UserCannotHaveDuplicateRoleRule(userId: Id, roleId: roleId, alreadyAssigned: alreadyAssigned));

            _roles.Add(new UserRole(Id, roleId));

            RotateSecurityStamp();
        }

        private static void CheckRule(IBusinessRule rule)
        {
            if (rule.IsBroken())
                throw new BusinessRuleValidationException(rule);
        }

        public void RemoveRole(RoleId roleId)
        {
            var role = _roles.Find(r => r.RoleId == roleId);
            if (role is null)
                throw new InvalidOperationException("User does not have this role.");
            _roles.Remove(role);

            RotateSecurityStamp();
        }

        public void AddMFADevice(string deviceName, string secretOrKey, string deviceType)
        {
            // در اینجا می‌توان بررسی کرد که تنها یک دستگاه TOTP فعال مجاز است و غیره.
            var device = new UserMFADevice(Id, deviceName, secretOrKey, deviceType);
            _mfaDevices.Add(device);
            // اگر اولین دستگاه باشد، MfaEnabled را فعال می‌کنیم
            if (!MfaEnabled)
                MfaEnabled = true;

            RotateSecurityStamp();
        }

        public void RemoveMFADevice(Guid deviceId)
        {
            var device = _mfaDevices.Find(d => d.Id == deviceId);
            if (device is null)
                throw new ArgumentException("MFA device not found.");
            _mfaDevices.Remove(device);
            if (_mfaDevices.Count == 0)
                MfaEnabled = false;

            RotateSecurityStamp();
        }

        public void ChangePassword(UserLoginMethod passwordMethod, string newPasswordHash, int historyCount = 5)
        {
            if (passwordMethod.UserId != Id || passwordMethod.Type != AuthenticationMethodType.Password)
                throw new ArgumentException("Invalid login method for password change.");

            _passwordHistories.Add(new UserPasswordHistory(Id, newPasswordHash));
            while (_passwordHistories.Count > historyCount)
                _passwordHistories.RemoveAt(0);

            passwordMethod.UpdatePasswordHash(newPasswordHash);
            RotateSecurityStamp();

        }

        public void AssignToBranch(BranchId branchId)
        {
            if (!_branches.Contains(branchId))
            {
                _branches.Add(branchId);
                UpdatedAtUtc = DateTime.UtcNow;
            }
        }

        public void UnassignFromBranch(BranchId branchId)
        {
            _branches.Remove(branchId);
            UpdatedAtUtc = DateTime.UtcNow;
        }

        #endregion
    }
}
