using MyERP.BuildingBlocks.Domain.Exceptions;

namespace MyERP.BuildingBlocks.Domain.Rules
{
    public static class BusinessRuleChecker
    {
        public static void CheckRule(IBusinessRule rule)
        {
            if (rule.IsBroken())
                throw new BusinessRuleValidationException(rule);
        }
    }

}
