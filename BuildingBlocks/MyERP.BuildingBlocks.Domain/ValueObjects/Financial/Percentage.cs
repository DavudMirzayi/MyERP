using MyERP.BuildingBlocks.Domain.Primitives;

namespace MyERP.BuildingBlocks.Domain.ValueObjects.Financial
{
	public class Percentage : ValueObject
	{
		public decimal Value { get; }

		public Percentage(decimal value)
		{
			if (value < 0 || value > 100)
				throw new ArgumentException("Percentage must be between 0 and 100", nameof(value));

			Value = value;
		}

		public decimal ToDecimal() => Value / 100;

		public static Percentage FromDecimal(decimal decimalValue)
		{
			if (decimalValue < 0 || decimalValue > 1)
				throw new ArgumentException("Decimal value must be between 0 and 1", nameof(decimalValue));

			return new Percentage(decimalValue * 100);
		}

		public Money ApplyTo(Money amount)
		{
			return amount.Multiply(ToDecimal());
		}

		public override string ToString()
		{
			return $"{Value:N2}%";
		}

		protected override IEnumerable<object> GetEqualityComponents()
		{
			yield return Value;
		}
	}

}
