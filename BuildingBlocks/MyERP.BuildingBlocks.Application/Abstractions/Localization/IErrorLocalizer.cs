using MyERP.BuildingBlocks.Application.Errors;
using System.Globalization;

namespace MyERP.BuildingBlocks.Application.Abstractions.Localization
{

    /// <summary>
    /// Responsible for converting raw Error objects into localized messages.
    /// </summary>
    public interface IErrorLocalizer
    {
        LocalizedError Localize(AppError error, CultureInfo culture);

        string LocalizeValidationMessage(string errorCode, CultureInfo culture, IReadOnlyDictionary<string, object?>? parameters = null, string? fallback = null);
    }
}
