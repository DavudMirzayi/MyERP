using MyERP.BuildingBlocks.Domain.Rules;

namespace MyERP.Modules.Identity.Domain.Rules
{
    public sealed class TokenExpirationMustBeInFutureRule : IBusinessRule
    {
        private readonly DateTime _expiresAtUtc;
        private readonly DateTime _nowUtc;

        public TokenExpirationMustBeInFutureRule(DateTime expiresAtUtc, DateTime nowUtc)
        {
            _expiresAtUtc = expiresAtUtc;
            _nowUtc = nowUtc;
        }

        public string Code => "Identity.UserToken.ExpirationMustBeInFuture";

        public string Message => "Token expiration date must be in the future.";

        public bool IsBroken()
        {
            return _expiresAtUtc <= _nowUtc;
        }

        public IReadOnlyDictionary<string, object?> Parameters =>
            new Dictionary<string, object?>
            {
                ["ExpiresAtUtc"] = _expiresAtUtc,
                ["NowUtc"] = _nowUtc
            };
    }
}
