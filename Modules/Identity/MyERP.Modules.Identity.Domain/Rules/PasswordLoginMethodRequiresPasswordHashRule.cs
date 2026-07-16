using MyERP.BuildingBlocks.Domain.Rules;

namespace MyERP.Modules.Identity.Domain.Rules
{
    public sealed class PasswordLoginMethodRequiresPasswordHashRule : IBusinessRule
    {
        private readonly string? _passwordHash;

        public PasswordLoginMethodRequiresPasswordHashRule(string? passwordHash)
        {
            _passwordHash = passwordHash;
        }

        public string Code => "Identity.UserLoginMethod.PasswordHashRequired";

        public string Message => "Password login method requires password hash.";

        public bool IsBroken()
        {
            return string.IsNullOrWhiteSpace(_passwordHash);
        }

        public IReadOnlyDictionary<string, object?> Parameters =>
            new Dictionary<string, object?>
            {
                ["PasswordHashProvided"] = !string.IsNullOrWhiteSpace(_passwordHash)
            };
    }
}
