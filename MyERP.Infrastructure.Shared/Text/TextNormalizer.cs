using MyERP.Infrastructure.Shared.Abstractions.Text;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MyERP.Infrastructure.Shared.Text
{ 
	public class TextNormalizer : ITextNormalizer
	{

		public string NormalizePersianText(string text)
		{
			if (string.IsNullOrWhiteSpace(text))
				return text;

			var normalized = text;

			// حذف فاصله‌های اضافی
			normalized = Regex.Replace(normalized, @"\s+", " ");

			// نرمال‌سازی نیم‌فاصله
			normalized = normalized.Replace((char)160, ' ') // نیم‌فاصله غیر استاندارد
								   .Replace((char)8204, ' ') // Zero-width non-joiner
								   .Replace((char)8205, ' '); // Zero-width joiner

			// تبدیل اعداد فارسی/عربی به انگلیسی
			normalized = NormalizeNumbers(normalized);

			// تبدیل حروف عربی به فارسی
			normalized = NormalizeArabicToPersian(normalized);

			// حذف کاراکترهای کنترل
			normalized = Regex.Replace(normalized, @"[\u0000-\u001F\u007F-\u009F]", "");

			return normalized.Trim();
		}

		private string NormalizeNumbers(string text)
		{
			var builder = new StringBuilder(text);

			// اعداد فارسی (۰-۹) به انگلیسی
			for (int i = 0; i < 10; i++)
			{
				builder.Replace((char)('۰' + i), (char)('0' + i));
			}

			// اعداد عربی (٠-٩) به انگلیسی
			for (int i = 0; i < 10; i++)
			{
				builder.Replace((char)('٠' + i), (char)('0' + i));
			}

			return builder.ToString();
		}

		private string NormalizeArabicToPersian(string text)
		{
			var builder = new StringBuilder(text);

			// تبدیل حروف عربی به فارسی
			var arabicToPersianMap = new Dictionary<char, char>
			{
				['ك'] = 'ک',
				['ي'] = 'ی',
				['ة'] = 'ه',
				['ؤ'] = 'و',
				['إ'] = 'ا',
				['أ'] = 'ا',
				['آ'] = 'آ',
				['ء'] = 'ء',
				['ۀ'] = 'ه',
			};

			foreach (var mapping in arabicToPersianMap)
			{
				builder.Replace(mapping.Key, mapping.Value);
			}

			return builder.ToString();
		}

		public string RemoveDiacritics(string text)
		{
			if (string.IsNullOrWhiteSpace(text))
				return text;

			var normalized = text.Normalize(NormalizationForm.FormD);
			var builder = new StringBuilder();

			foreach (var c in normalized)
			{
				var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
				if (unicodeCategory != UnicodeCategory.NonSpacingMark)
				{
					builder.Append(c);
				}
			}

			return builder.ToString().Normalize(NormalizationForm.FormC);
		}

		public string GenerateSlug(string text)
		{
			var normalized = NormalizePersianText(text);
			normalized = RemoveDiacritics(normalized);

			// تبدیل به حروف کوچک
			normalized = normalized.ToLowerInvariant();

			// حذف کاراکترهای غیرمجاز
			normalized = Regex.Replace(normalized, @"[^a-z0-9\u0600-\u06FF\s-]", "");

			// جایگزینی فاصله با خط تیره
			normalized = Regex.Replace(normalized, @"\s+", "-");

			// حذف خط تیره‌های تکراری
			normalized = Regex.Replace(normalized, @"-+", "-");

			// حذف خط تیره از ابتدا و انتها
			normalized = normalized.Trim('-');

			return normalized;
		}

	}

}
