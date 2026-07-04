using MyERP.BuildingBlocks.Domain.Primitives;

namespace MyERP.BuildingBlocks.Domain.ValueObjects.Financial
{
    public class Currency : ValueObject
    {
        public string Code { get; }
        public string Symbol { get; }
        public string Name { get; }
        public int DecimalPlaces { get; }
        public decimal ExchangeRate { get; private set; }
        public DateTime ExchangeRateDate { get; private set; }

        // سازنده اصلی
        public Currency(string code, string symbol, string name, int decimalPlaces = 2)
        {
            ValidateCode(code);

            Code = code.ToUpperInvariant();
            Symbol = symbol;
            Name = name;
            DecimalPlaces = decimalPlaces;
            ExchangeRate = 1m;
            ExchangeRateDate = DateTime.UtcNow;
        }

        // سازنده با نرخ تبدیل
        public Currency(string code, string symbol, string name, decimal exchangeRate)
            : this(code, symbol, name, 2)
        {
            if (exchangeRate <= 0)
                throw new ArgumentException("Exchange rate must be positive", nameof(exchangeRate));

            ExchangeRate = exchangeRate;
        }

        // سازنده کامل
        public Currency(string code, string symbol, string name, int decimalPlaces, decimal exchangeRate, DateTime exchangeRateDate)
        {
            ValidateCode(code);

            Code = code.ToUpperInvariant();
            Symbol = symbol;
            Name = name;
            DecimalPlaces = decimalPlaces;
            ExchangeRate = exchangeRate;
            ExchangeRateDate = exchangeRateDate;
        }

        private void ValidateCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code) || code.Length != 3)
                throw new ArgumentException("Currency code must be 3 characters", nameof(code));
        }

        public void UpdateExchangeRate(decimal newRate, DateTime date)
        {
            if (newRate <= 0)
                throw new ArgumentException("Exchange rate must be positive", nameof(newRate));

            ExchangeRate = newRate;
            ExchangeRateDate = date;
        }

        public void UpdateExchangeRate(decimal newRate)
        {
            UpdateExchangeRate(newRate, DateTime.UtcNow);
        }

        // ✅ متد ConvertTo برای Money (اختیاری - می‌تواند در Money باشد)
        public Money ConvertTo(Money money, Currency targetCurrency)
        {
            if (money == null)
                throw new ArgumentNullException(nameof(money));
            if (targetCurrency == null)
                throw new ArgumentNullException(nameof(targetCurrency));

            return money.ConvertTo(targetCurrency);
        }

        // ✅ متد ConvertTo برای مقدار عددی
        public decimal ConvertTo(decimal amount, Currency targetCurrency)
        {
            if (targetCurrency == null)
                throw new ArgumentNullException(nameof(targetCurrency));

            if (Equals(targetCurrency))
                return amount;

            var amountInBase = amount * this.ExchangeRate;
            return amountInBase / targetCurrency.ExchangeRate;
        }

        // ✅ متد استاتیک برای تبدیل
        public static Money Convert(Money money, Currency targetCurrency)
        {
            if (money == null)
                throw new ArgumentNullException(nameof(money));

            return money.ConvertTo(targetCurrency);
        }

        // ✅ متدهای فکتوری برای ارزهای رایج
        public static Currency USD() => new("USD", "$", "US Dollar", 2);
        public static Currency EUR() => new("EUR", "€", "Euro", 2);
        public static Currency IRR() => new("IRR", "﷼", "Iranian Rial", 0);
        public static Currency GBP() => new("GBP", "£", "British Pound", 2);

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Code;
        }

        public override string ToString() => $"{Code} ({Symbol}) - {Name}";
    }
}

