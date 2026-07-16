using MyERP.BuildingBlocks.Domain.Rules;
using MyERP.Modules.Identity.Domain.Enums;

namespace MyERP.Modules.Identity.Domain.Rules
{
    public sealed class ExternalLoginMethodRequiresProviderIdentifierRule : IBusinessRule
    {
        private readonly AuthenticationMethodType _type;
        private readonly string? _providerIdentifier;

        public ExternalLoginMethodRequiresProviderIdentifierRule(
            AuthenticationMethodType type,
            string? providerIdentifier)
        {
            _type = type;
            _providerIdentifier = providerIdentifier;
        }

        public string Code => "Identity.UserLoginMethod.ProviderIdentifierRequired";

        public string Message => "External login method requires provider identifier.";

        public bool IsBroken()
        {
            return _type != AuthenticationMethodType.Password &&
                   string.IsNullOrWhiteSpace(_providerIdentifier);
        }

        public IReadOnlyDictionary<string, object?> Parameters =>
            new Dictionary<string, object?>
            {
                ["AuthenticationMethodType"] = _type.ToString(),
                ["ProviderIdentifier"] = _providerIdentifier
            };
    }
}
