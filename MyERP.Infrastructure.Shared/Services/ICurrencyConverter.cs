using MyERP.BuildingBlocks.Domain.ValueObjects.Financial;

namespace MyERP.Infrastructure.Shared.Services
{
	public interface ICurrencyConverter
	{
		void UpdateExchangeRate(string currencyCode, decimal rate, DateTime effectiveDate);
		Money Convert(Money source, string targetCurrencyCode);
		Money Convert(Money source, Currency targetCurrency);
		Currency GetCurrency(string currencyCode);
		IEnumerable<Currency> GetAllCurrencies();
		void AddCurrency(Currency currency);
		decimal GetExchangeRate(string fromCurrencyCode, string toCurrencyCode);
	}
}
