using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.BuildingBlocks.Common.Exceptions

{
    public static class NumberExtensions
    {
        /// <summary>تبدیل عدد صحیح به نمایش فارسی با جداکننده هزارگان</summary>
        public static string ToPersianString(this int value, bool withSeparator = true)
            => withSeparator
                ? value.ToString("N0").ToPersianDigits()
                : value.ToString().ToPersianDigits();

        public static string ToPersianString(this long value, bool withSeparator = true)
            => withSeparator
                ? value.ToString("N0").ToPersianDigits()
                : value.ToString().ToPersianDigits();

        /// <summary>تبدیل عدد به حروف فارسی (برای مبالغ)</summary>
        public static string ToWords(this long number)
        {
            if (number == 0) return "صفر";
            if (number < 0) return "منفی " + ToWords(-number);

            return ConvertToWords(number);
        }

        public static string ToWords(this decimal number)
        {
            var intPart = (long)Math.Truncate(number);
            var fracPart = number - intPart;

            if (fracPart == 0) return intPart.ToWords();

            // تبدیل قسمت اعشاری
            var fracStr = number.ToCleanString().Split('.')[1];
            var fracValue = long.Parse(fracStr);
            var fracWords = fracValue.ToWords();
            var fracUnit = fracStr.Length switch
            {
                1 => "دهم",
                2 => "صدم",
                3 => "هزارم",
                _ => $"یک در ده به توان {fracStr.Length}"
            };

            return intPart == 0
                ? $"{fracWords} {fracUnit}"
                : $"{intPart.ToWords()} و {fracWords} {fracUnit}";
        }

        private static string ConvertToWords(long number)
        {
            if (number == 0) return string.Empty;

            string[] ones =
            [
                "", "یک", "دو", "سه", "چهار", "پنج", "شش", "هفت", "هشت", "نه",
            "ده", "یازده", "دوازده", "سیزده", "چهارده", "پانزده", "شانزده",
            "هفده", "هجده", "نوزده"
            ];

            string[] tens =
            [
                "", "ده", "بیست", "سی", "چهل", "پنجاه", "شصت", "هفتاد", "هشتاد", "نود"
            ];

            string[] hundreds =
            [
                "", "صد", "دویست", "سیصد", "چهارصد", "پانصد", "ششصد", "هفتصد", "هشتصد", "نهصد"
            ];

            var parts = new List<string>();

            if (number >= 1_000_000_000_000L)
            {
                parts.Add(ConvertToWords(number / 1_000_000_000_000L) + " تریلیون");
                number %= 1_000_000_000_000L;
            }
            if (number >= 1_000_000_000L)
            {
                parts.Add(ConvertToWords(number / 1_000_000_000L) + " میلیارد");
                number %= 1_000_000_000L;
            }
            if (number >= 1_000_000L)
            {
                parts.Add(ConvertToWords(number / 1_000_000L) + " میلیون");
                number %= 1_000_000L;
            }
            if (number >= 1_000L)
            {
                parts.Add(ConvertToWords(number / 1_000L) + " هزار");
                number %= 1_000L;
            }
            if (number >= 100L)
            {
                parts.Add(hundreds[number / 100]);
                number %= 100L;
            }
            if (number >= 20L)
            {
                parts.Add(tens[number / 10]);
                number %= 10L;
            }
            if (number > 0L)
            {
                parts.Add(ones[number]);
            }

            return string.Join(" و ", parts.Where(p => !string.IsNullOrEmpty(p)));
        }
    }

}
