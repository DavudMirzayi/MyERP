using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Domain.Entities
{

    public sealed class UserPasswordHistory : Entity<Guid>
    {
        public Guid Id { get; private set; }
        public UserId UserId { get; private set; }
        public string PasswordHash { get; private set; }
        public DateTime CreatedAtUtc { get; private set; }

        internal UserPasswordHistory(UserId userId, string passwordHash)
        {
            Id = Guid.NewGuid();
            UserId = userId ?? throw new ArgumentNullException(nameof(userId));
            PasswordHash = passwordHash ?? throw new ArgumentNullException(nameof(passwordHash));
            CreatedAtUtc = DateTime.UtcNow;
        }

        // سازنده بدون پارامتر برای EF Core
        private UserPasswordHistory() { }
    }

}
