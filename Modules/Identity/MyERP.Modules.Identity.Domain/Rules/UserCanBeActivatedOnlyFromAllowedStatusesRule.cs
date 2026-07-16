using MyERP.BuildingBlocks.Domain.Rules;
using MyERP.Modules.Identity.Domain.Enums;

namespace MyERP.Modules.Identity.Domain.Rules
{
    public sealed class UserCanBeActivatedOnlyFromAllowedStatusesRule : IBusinessRule
    {
        private readonly UserStatus _status;

        public UserCanBeActivatedOnlyFromAllowedStatusesRule(UserStatus status)
        {
            _status = status;
        }

        public string Code => "Identity.User.ActivationFromStatusNotAllowed";

        public string Message => "User cannot be activated from current status.";

        public bool IsBroken()
        {
            return _status is not UserStatus.Inactive
                and not UserStatus.Locked
                and not UserStatus.Suspended;
        }

        public IReadOnlyDictionary<string, object?> Parameters =>
            new Dictionary<string, object?>
            {
                ["Status"] = _status.ToString(),
                ["AllowedStatuses"] = new[]
                {
                    UserStatus.Inactive.ToString(),
                    UserStatus.Locked.ToString(),
                    UserStatus.Suspended.ToString()
                }
            };
    }
}

