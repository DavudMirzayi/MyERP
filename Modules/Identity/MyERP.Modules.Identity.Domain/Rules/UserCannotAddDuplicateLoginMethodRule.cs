using MyERP.BuildingBlocks.Domain.Rules;

namespace MyERP.Modules.Identity.Domain.Rules
{
    public sealed class UserCannotAddDuplicateLoginMethodRule : IBusinessRule
    {
        private readonly bool _alreadyExists;

        public UserCannotAddDuplicateLoginMethodRule(bool alreadyExists)
        {
            _alreadyExists = alreadyExists;
        }

        public string Code => "Identity.UserLoginMethod.DuplicateNotAllowed";

        public string Message => "User already has this login method.";

        public bool IsBroken()
        {
            return _alreadyExists;
        }

        public IReadOnlyDictionary<string, object?> Parameters =>
            new Dictionary<string, object?>
            {
                ["AlreadyExists"] = _alreadyExists
            };
    }
}
