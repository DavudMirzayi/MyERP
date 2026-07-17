using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.Modules.Identity.Domain.Enums;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Domain.Entities
{
    public sealed class UserLoginMethod : Entity<Guid>
    {
        #region Properies
        public Guid Id { get; private set; }
        public UserId UserId { get; private set; }
        public AuthenticationMethodType Type { get; private set; }
        public string? ProviderIdentifier { get; private set; }
        public string? PasswordHash { get; private set; }
        public bool IsPrimary { get; private set; }
        public DateTime CreatedAtUtc { get; private set; }
        //public string Provider { get; private set; } = string.Empty;
        //public string Identifier { get; private set; } = string.Empty;
        //public string SecretHash { get; private set; } = string.Empty;
        #endregion

        #region Ctor
        internal UserLoginMethod(UserId userId, AuthenticationMethodType type, string? providerIdentifier, string? passwordHash, bool isPrimary)
        {
            Id = Guid.NewGuid();
            UserId = userId ?? throw new ArgumentNullException(nameof(userId));
            Type = type;
            ProviderIdentifier = providerIdentifier;
            PasswordHash = passwordHash;
            IsPrimary = isPrimary;
            CreatedAtUtc = DateTime.UtcNow;
        }

        //private UserLoginMethod(Guid id, UserId userId, string provider, string identifier, string secretHash, bool isPrimary) : base(id)
        //{
        //    UserId = userId;
        //    Provider = provider;
        //    Identifier = identifier;
        //    SecretHash = secretHash;
        //    IsPrimary = isPrimary;
        //}

        private UserLoginMethod() { }
        #endregion
        internal void UpdatePasswordHash(string newHash)
        {
            if (Type != AuthenticationMethodType.Password)
                throw new InvalidOperationException("Cannot set password for non-password method.");
            PasswordHash = newHash;
        }

        internal void SetPrimary(bool isPrimary)
        {
            IsPrimary = isPrimary;
        }
    }

}
