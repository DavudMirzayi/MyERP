using MyERP.BuildingBlocks.Application.Abstractions.Normalization;
using System.Text;

namespace MyERP.BuildingBlocks.Infrastructure.Normalization
{
    internal class NationalCodeNormalizer : INationalCodeNormalizer
    {
        public string NormalizeNationalCode(string nationalCode)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(nationalCode);

            var digits = ExtractDigits(nationalCode);
            return digits;
        }

        private static string ExtractDigits(string input)
        {
            var builder = new StringBuilder(input.Length);

            foreach (var ch in input.Trim())
            {
                if (char.IsDigit(ch))
                {
                    builder.Append(ch);
                }
            }

            return builder.ToString();
        }
    }
}
