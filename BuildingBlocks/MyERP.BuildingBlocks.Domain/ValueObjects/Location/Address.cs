using MyERP.BuildingBlocks.Domain.Primitives;

namespace MyERP.BuildingBlocks.Domain.ValueObjects.Location
{
	public class Address : ValueObject
	{
		public string Country { get; }
		public string Province { get; }
		public string City { get; }
		public string District { get; }
		public string Street { get; }
		public string PostalCode { get; }
		public string BuildingNumber { get; }
		public string? UnitNumber { get; }

		public Address(
			string country,
			string province,
			string city,
			string district,
			string street,
			string postalCode,
			string buildingNumber,
			string? unitNumber = null)
		{
			Country = country ?? throw new ArgumentNullException(nameof(country));
			Province = province ?? throw new ArgumentNullException(nameof(province));
			City = city ?? throw new ArgumentNullException(nameof(city));
			District = district ?? throw new ArgumentNullException(nameof(district));
			Street = street ?? throw new ArgumentNullException(nameof(street));
			PostalCode = postalCode ?? throw new ArgumentNullException(nameof(postalCode));
			BuildingNumber = buildingNumber ?? throw new ArgumentNullException(nameof(buildingNumber));
			UnitNumber = unitNumber;

			Validate();
		}

		private void Validate()
		{
			if (string.IsNullOrWhiteSpace(Country))
				throw new ArgumentException("Country is required", nameof(Country));

			if (string.IsNullOrWhiteSpace(Province))
				throw new ArgumentException("Province is required", nameof(Province));

			if (string.IsNullOrWhiteSpace(City))
				throw new ArgumentException("City is required", nameof(City));
		}

		public string GetFullAddress()
		{
			var parts = new List<string>
		{
			Country,
			Province,
			City,
			District,
			Street,
			BuildingNumber
		};

			if (!string.IsNullOrWhiteSpace(UnitNumber))
				parts.Add($"واحد {UnitNumber}");

			parts.Add(PostalCode);

			return string.Join("، ", parts.Where(p => !string.IsNullOrWhiteSpace(p)));
		}

		public override string ToString()
		{
			return GetFullAddress();
		}

		protected override IEnumerable<object> GetEqualityComponents()
		{
			yield return Country.ToLower();
			yield return Province.ToLower();
			yield return City.ToLower();
			yield return District.ToLower();
			yield return Street.ToLower();
			yield return PostalCode.ToLower();
			yield return BuildingNumber.ToLower();
			yield return UnitNumber?.ToLower() ?? string.Empty;
		}
	}

}
