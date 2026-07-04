using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyERP.Infrastructure.Shared.Abstractions.Text
{
	public interface ITextNormalizer
	{
		string NormalizePersianText(string text);
		string RemoveDiacritics(string text);
		string GenerateSlug(string text);
	}

}
