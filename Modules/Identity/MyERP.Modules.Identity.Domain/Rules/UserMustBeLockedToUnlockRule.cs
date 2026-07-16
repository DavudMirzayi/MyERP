using MyERP.BuildingBlocks.Domain.Rules;
using MyERP.Modules.Identity.Domain.Enums;

namespace MyERP.Modules.Identity.Domain.Rules
{
    public sealed class UserMustBeLockedToUnlockRule : IBusinessRule
    {
        private readonly UserStatus _status;

        public UserMustBeLockedToUnlockRule(UserStatus status)
        {
            _status = status;
        }

        public string Code => "Identity.User.UnlockRequiresLockedStatus";

        public string Message => "User account is not locked.";

        public bool IsBroken()
        {
            return _status != UserStatus.Locked;
        }

        public IReadOnlyDictionary<string, object?> Parameters =>
            new Dictionary<string, object?>
            {
                ["Status"] = _status.ToString()
            };
    }
}

