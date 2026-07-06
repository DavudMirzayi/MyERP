using MyERP.BuildingBlocks.Domain.Rules;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Domain.Rules
{

    /// <summary>
    /// Ensures that a user cannot have the same role assigned more than once.
    /// </summary>
    public sealed class UserCannotHaveDuplicateRoleRule : IBusinessRule
    {
        private readonly UserId _userId;
        private readonly RoleId _roleId;
        private readonly bool _alreadyAssigned;

        public UserCannotHaveDuplicateRoleRule(
            UserId userId,
            RoleId roleId,
            bool alreadyAssigned)
        {
            _userId = userId;
            _roleId = roleId;
            _alreadyAssigned = alreadyAssigned;
        }

        public string Code => "Identity.User.DuplicateRoleAssignment";

        public string Message => "The role is already assigned to the user.";

        public bool IsBroken() => _alreadyAssigned;

        public IReadOnlyDictionary<string, object?> Parameters =>
            new Dictionary<string, object?>
            {
                ["UserId"] = _userId,
                ["RoleId"] = _roleId
            };
    }
}
