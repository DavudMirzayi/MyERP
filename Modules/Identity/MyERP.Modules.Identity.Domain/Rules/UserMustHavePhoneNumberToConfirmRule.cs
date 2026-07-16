using MyERP.BuildingBlocks.Domain.Rules;

namespace MyERP.Modules.Identity.Domain.Rules
{
    public sealed class UserMustHavePhoneNumberToConfirmRule : IBusinessRule
    {
        private readonly bool _hasPhoneNumber;

        public UserMustHavePhoneNumberToConfirmRule(bool hasPhoneNumber)
        {
            _hasPhoneNumber = hasPhoneNumber;
        }

        public string Code => "Identity.User.PhoneNumberRequiredForConfirmation";

        public string Message => "Cannot confirm phone number when user has no phone number.";

        public bool IsBroken()
        {
            return !_hasPhoneNumber;
        }

        public IReadOnlyDictionary<string, object?> Parameters =>
            new Dictionary<string, object?>
            {
                ["HasPhoneNumber"] = _hasPhoneNumber
            };
    }
}

