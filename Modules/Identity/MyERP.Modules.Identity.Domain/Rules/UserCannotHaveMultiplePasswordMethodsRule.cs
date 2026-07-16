using MyERP.BuildingBlocks.Domain.Rules;
using MyERP.Modules.Identity.Domain.Entities;
using MyERP.Modules.Identity.Domain.Enums;

namespace MyERP.Modules.Identity.Domain.Rules
{
    public sealed class UserCannotHaveMultiplePasswordMethodsRule : IBusinessRule
    {
        private readonly IEnumerable<UserLoginMethod> _methods;

        public UserCannotHaveMultiplePasswordMethodsRule(IEnumerable<UserLoginMethod> methods)
        {
            _methods = methods;
        }

        public string Code => "Identity.User.MultiplePasswordMethods";
        public string Message => "User cannot have more than one password-based login method.";
        public bool IsBroken() => _methods.Any(x => x.Type == AuthenticationMethodType.Password);
        public IReadOnlyDictionary<string, object?> Parameters => new Dictionary<string, object?>();
    }

}
