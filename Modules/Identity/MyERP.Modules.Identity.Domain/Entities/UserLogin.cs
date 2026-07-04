using MyERP.BuildingBlocks.Domain.Guards;
using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.Modules.Identity.Domain.ValueObjects;

//ذخیره RefreshToken
//پشتیبانی از Token Rotation
//پشتیبانی از Token Revocation
//جلوگیری از Token Reuse Attack
//امکان Logout از همه دستگاه‌ها
//امکان ردیابی Device

namespace MyERP.Modules.Identity.Domain.Entities
{
    public sealed class UserLogin : Entity<Guid>
    {
        public UserId UserId { get; private set; }
        public string LoginProvider { get; private set; }   // "Google" | "Microsoft"
        public string ProviderKey { get; private set; }
        public string? DisplayName { get; private set; }
        public DateTime LinkedAt { get; private set; }

        private UserLogin() { } // EF

        public static UserLogin Create(UserId userId, string loginProvider, string providerKey, string? displayName = null)
        {
          //  Guard.AgainstEmptyGuid(userId, nameof(userId));
            Guard.AgainstNullOrWhiteSpace(loginProvider, nameof(loginProvider));
            Guard.AgainstNullOrWhiteSpace(providerKey, nameof(providerKey));

            return new UserLogin
            {
                //Id = NewId.Next(),
                UserId = userId,
                LoginProvider = loginProvider,
                ProviderKey = providerKey,
                DisplayName = displayName,
                LinkedAt = DateTime.UtcNow
            };
        }
        

    }
}
