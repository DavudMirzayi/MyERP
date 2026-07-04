using MyERP.BuildingBlocks.Domain.ValueObjects.Financial;

namespace MyERP.Infrastructure.Shared.Services
{


    public class CurrencyConverter : ICurrencyConverter
    {
        private readonly Dictionary<string, Currency> _currencies = new();
        private readonly object _lock = new();

        public CurrencyConverter()
        {
            // ارزهای پیش‌فرض
            InitializeDefaultCurrencies();
        }

        private void InitializeDefaultCurrencies()
        {
            // ریال ایران (ارز پایه)
            var rial = new Currency("IRR", "﷼", "ریال ایران", 0);
            rial.UpdateExchangeRate(1m, DateTime.UtcNow);
            _currencies["IRR"] = rial;

            // دلار آمریکا
            var usd = new Currency("USD", "$", "دلار آمریکا", 2);
            usd.UpdateExchangeRate(50000m, DateTime.UtcNow); // نرخ نمونه
            _currencies["USD"] = usd;

            // یورو
            var eur = new Currency("EUR", "€", "یورو", 2);
            eur.UpdateExchangeRate(53000m, DateTime.UtcNow); // نرخ نمونه
            _currencies["EUR"] = eur;
        }

        public void UpdateExchangeRate(string currencyCode, decimal rate, DateTime effectiveDate)
        {
            if (string.IsNullOrWhiteSpace(currencyCode))
                throw new ArgumentException("Currency code is required", nameof(currencyCode));

            if (rate <= 0)
                throw new ArgumentException("Exchange rate must be positive", nameof(rate));

            lock (_lock)
            {
                if (_currencies.TryGetValue(currencyCode.ToUpperInvariant(), out var currency))
                {
                    currency.UpdateExchangeRate(rate, effectiveDate);
                }
                else
                {
                    throw new InvalidOperationException($"Currency '{currencyCode}' not found");
                }
            }
        }

        public Money Convert(Money source, string targetCurrencyCode)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            var targetCurrency = GetCurrency(targetCurrencyCode);

            if (source.Currency.Code == targetCurrency.Code)
                return source;

            var amountInBase = source.Amount * source.Currency.ExchangeRate;
            var amountInTarget = amountInBase / targetCurrency.ExchangeRate;

            return new Money(amountInTarget, targetCurrency);
        }

        public Money Convert(Money source, Currency targetCurrency)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            if (targetCurrency == null)
                throw new ArgumentNullException(nameof(targetCurrency));

            return source.Currency.ConvertTo(source, targetCurrency);
        }

        public Currency GetCurrency(string currencyCode)
        {
            if (string.IsNullOrWhiteSpace(currencyCode))
                throw new ArgumentException("Currency code is required", nameof(currencyCode));

            lock (_lock)
            {
                if (_currencies.TryGetValue(currencyCode.ToUpperInvariant(), out var currency))
                {
                    return currency;
                }

                throw new InvalidOperationException($"Currency '{currencyCode}' not found");
            }
        }

        public IEnumerable<Currency> GetAllCurrencies()
        {
            lock (_lock)
            {
                return _currencies.Values.ToList();
            }
        }

        public void AddCurrency(Currency currency)
        {
            if (currency == null)
                throw new ArgumentNullException(nameof(currency));

            lock (_lock)
            {
                _currencies[currency.Code] = currency;
            }
        }

        public decimal GetExchangeRate(string fromCurrencyCode, string toCurrencyCode)
        {
            var fromCurrency = GetCurrency(fromCurrencyCode);
            var toCurrency = GetCurrency(toCurrencyCode);

            if (fromCurrency.Code == toCurrency.Code)
                return 1m;

            return fromCurrency.ExchangeRate / toCurrency.ExchangeRate;
        }
    }

}
