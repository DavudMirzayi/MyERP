using MyERP.BuildingBlocks.Domain.Exceptions;

namespace MyERP.Modules.Identity.Application.Exceptions
{
    /// <summary>
    /// خطای نقض قانون کسب‌وکار
    /// </summary>
    public sealed class BusinessRuleViolationException : DomainException
    {
        public BusinessRuleViolationException(string code, IReadOnlyDictionary<string, object?>? parameters = null) : base(code, parameters)
        {
        }

        public string RuleName { get; }

        //public BusinessRuleViolationException(string ruleName, string message)
        //    : base($"Business rule '{ruleName}' violated: {message}", "BUSINESS_RULE_VIOLATION")
        //{
        //    RuleName = ruleName;
        //    Parameters.Add("RuleName", ruleName);
        //}
    }
}
