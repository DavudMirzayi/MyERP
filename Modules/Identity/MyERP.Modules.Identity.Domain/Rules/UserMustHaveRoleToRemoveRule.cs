using MyERP.BuildingBlocks.Domain.Rules;

namespace MyERP.Modules.Identity.Domain.Rules
{
    public sealed class UserMustHaveRoleToRemoveRule : IBusinessRule
    {
        private readonly bool _hasRole;

        public UserMustHaveRoleToRemoveRule(bool hasRole)
        {
            _hasRole = hasRole;
        }

        public string Code => "Identity.UserRole.RoleMustExistToRemove";

        public string Message => "User does not have this role.";

        public bool IsBroken()
        {
            return !_hasRole;
        }

        public IReadOnlyDictionary<string, object?> Parameters =>
            new Dictionary<string, object?>
            {
                ["HasRole"] = _hasRole
            };
    }
}

