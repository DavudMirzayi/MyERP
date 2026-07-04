using MyERP.BuildingBlocks.Domain.Rules;

namespace MyERP.BuildingBlocks.Domain.Exceptions
{

    /// <summary>
    /// خطای نقض قوانین کسب‌وکار
    /// </summary>

    /// <summary>
    /// Exception thrown when a domain business rule is violated.
    /// </summary>
    public sealed class BusinessRuleValidationException : DomainException
    {

        public IBusinessRule Rule { get; }

        public BusinessRuleValidationException(IBusinessRule rule) : base(code: rule.Code, parameters: rule.Parameters)
        {
            Rule = rule;
        }

    }

}
