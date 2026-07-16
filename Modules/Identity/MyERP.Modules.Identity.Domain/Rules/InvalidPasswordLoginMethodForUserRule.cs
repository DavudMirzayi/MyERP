using MyERP.BuildingBlocks.Domain.Rules;

namespace MyERP.Modules.Identity.Domain.Rules
{
        public sealed class InvalidPasswordLoginMethodForUserRule : IBusinessRule
        {
            public string Code => "Identity.UserLoginMethod.InvalidPasswordMethod";

            public string Message => "Invalid password login method for this user.";

            public bool IsBroken() => true;

            public IReadOnlyDictionary<string, object?> Parameters =>
                new Dictionary<string, object?>();
        }


}
