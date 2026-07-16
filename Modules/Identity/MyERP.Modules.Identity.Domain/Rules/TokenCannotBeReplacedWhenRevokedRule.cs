using MyERP.BuildingBlocks.Domain.Rules;

namespace MyERP.Modules.Identity.Domain.Rules
{
    public sealed class TokenCannotBeReplacedWhenRevokedRule : IBusinessRule
    {
        private readonly bool _isRevoked;

        public TokenCannotBeReplacedWhenRevokedRule(bool isRevoked)
        {
            _isRevoked = isRevoked;
        }

        public string Code => "Identity.UserToken.CannotReplaceRevokedToken";

        public string Message => "Revoked token cannot be replaced.";

        public bool IsBroken()
        {
            return _isRevoked;
        }

        public IReadOnlyDictionary<string, object?> Parameters =>
            new Dictionary<string, object?>
            {
                ["IsRevoked"] = _isRevoked
            };
    }
}

