using MyERP.BuildingBlocks.Application.Abstractions.Normalization;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.BuildingBlocks.Infrastructure.Normalization
{
    internal class MobileNumberNormalizer : IMobileNumberNormalizer
    {
        public string NormalizeMobileNumber(string phoneNumber)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);

            var digits = ExtractDigits(phoneNumber);

            if (digits.StartsWith("0098", StringComparison.Ordinal))
            {
                digits = "0" + digits[4..];
            }
            else if (digits.StartsWith("98", StringComparison.Ordinal))
            {
                digits = "0" + digits[2..];
            }

            if (digits.Length == 10 && digits.StartsWith("9", StringComparison.Ordinal))
            {
                digits = "0" + digits;
            }

            if (digits.Length != 11 || !digits.StartsWith("09", StringComparison.Ordinal))
            {
                throw new ArgumentException("Invalid Iranian phone number format.", nameof(phoneNumber));
            }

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
