using MyERP.BuildingBlocks.Domain.Rules;

namespace MyERP.Modules.Identity.Domain.Rules
{
    public sealed class TokenRevocationReasonIsRequiredRule : IBusinessRule
    {
        private readonly string? _reason;

        public TokenRevocationReasonIsRequiredRule(string? reason)
        {
            _reason = reason;
        }

        public string Code => "Identity.UserToken.RevocationReasonRequired";

        public string Message => "Token revocation reason is required.";

        public bool IsBroken()
        {
            return string.IsNullOrWhiteSpace(_reason);
        }

        public IReadOnlyDictionary<string, object?> Parameters =>
            new Dictionary<string, object?>
            {
                ["ReasonProvided"] = !string.IsNullOrWhiteSpace(_reason)
            };
    }
}
