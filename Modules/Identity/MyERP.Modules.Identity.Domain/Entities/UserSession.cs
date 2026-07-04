using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Domain.Entities
{
    public sealed class UserSession : Entity<Guid>
    {
        public UserId UserId { get; private set; }

        private UserSession()
        {
        }

        public UserSession(Guid id, UserId userId) : base(id)
        {
            UserId = userId;
        }
    }
}
