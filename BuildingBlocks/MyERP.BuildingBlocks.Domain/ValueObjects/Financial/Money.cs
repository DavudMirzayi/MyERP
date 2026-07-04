using MyERP.BuildingBlocks.Domain.Primitives;

namespace MyERP.BuildingBlocks.Domain.ValueObjects.Financial
{
    public class Money : ValueObject
    {
        public decimal Amount { get; }
        public Currency Currency { get; }

        public Money(decimal amount, Currency currency)
        {
            if (amount < 0)
                throw new ArgumentException("Amount cannot be negative", nameof(amount));

            Amount = amount;
            Currency = currency ?? throw new ArgumentNullException(nameof(currency));
        }

        public static Money Zero(Currency currency) => new(0m, currency);

        public Money Add(Money other)
        {
            if (!Currency.Equals(other.Currency))
                throw new InvalidOperationException("Cannot add money with different currencies");

            return new Money(Amount + other.Amount, Currency);
        }

        public Money Subtract(Money other)
        {
            if (!Currency.Equals(other.Currency))
                throw new InvalidOperationException("Cannot subtract money with different currencies");

            if (Amount < other.Amount)
                throw new InvalidOperationException("Insufficient funds");

            return new Money(Amount - other.Amount, Currency);
        }

        public Money Multiply(decimal multiplier) => new(Amount * multiplier, Currency);

        public Money Divide(decimal divisor)
        {
            if (divisor == 0)
                throw new DivideByZeroException("Cannot divide by zero");

            return new Money(Amount / divisor, Currency);
        }

        // ✅ متد تبدیل به ارز دیگر (اضافه شده)
        public Money ConvertTo(Currency targetCurrency)
        {
            if (targetCurrency == null)
                throw new ArgumentNullException(nameof(targetCurrency));

            if (Currency.Equals(targetCurrency))
                return this;

            var convertedAmount = Amount * (Currency.ExchangeRate / targetCurrency.ExchangeRate);
            return new Money(convertedAmount, targetCurrency);
        }

        // ✅ متد تبدیل با نرخ مشخص (اضافه شده)
        public Money ConvertWithRate(Currency targetCurrency, decimal exchangeRate)
        {
            if (targetCurrency == null)
                throw new ArgumentNullException(nameof(targetCurrency));

            if (exchangeRate <= 0)
                throw new ArgumentException("Exchange rate must be positive", nameof(exchangeRate));

            var convertedAmount = Amount * exchangeRate;
            return new Money(convertedAmount, targetCurrency);
        }

        public override string ToString() => $"{Amount:N2} {Currency.Code}";

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Amount;
            yield return Currency;
        }
    }
}

