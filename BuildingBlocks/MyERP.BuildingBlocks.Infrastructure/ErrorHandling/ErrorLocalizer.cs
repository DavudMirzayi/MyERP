using Microsoft.Extensions.Localization;
using MyERP.BuildingBlocks.Application.Abstractions.Localization;
using MyERP.BuildingBlocks.Application.Errors;
using MyERP.BuildingBlocks.Application.Resources;
using System.Globalization;

namespace MyERP.BuildingBlocks.Infrastructure.ErrorHandling
{

    /// <summary>
    /// Default implementation that resolves localized messages from RESX resources.
    /// </summary>
    public sealed class ErrorLocalizer : IErrorLocalizer
    {
        private readonly IStringLocalizer<SharedResource> _localizer;

        public ErrorLocalizer(IStringLocalizer<SharedResource> localizer)
        {
            _localizer = localizer;
        }

        public LocalizedError Localize(AppError error, CultureInfo culture)
        {
            var title = Get(error.Code + ".Title", culture);
            var detail = Get(error.Code, culture) ?? error.DefaultMessage ?? error.Code;

            return new LocalizedError(error.Code, error.ErrorType, title ?? error.ErrorType.ToString(), Replace(detail, error.Parameters), error.Parameters, error.Metadata);
        }

        public string LocalizeValidationMessage(string errorCode, CultureInfo culture, IReadOnlyDictionary<string, object?>? parameters = null, string? fallback = null)
        {
            var message = Get(errorCode, culture) ?? fallback ?? errorCode;
            return Replace(message, parameters);
        }

        private string? Get(string key, CultureInfo culture)
        {
            var previous = CultureInfo.CurrentUICulture;

            CultureInfo.CurrentUICulture = culture;

            var value = _localizer[key];

            CultureInfo.CurrentUICulture = previous;

            return value.ResourceNotFound ? null : value.Value;
        }

        private static string Replace(string template, IReadOnlyDictionary<string, object?>? parameters)
        {
            if (parameters == null)
                return template;

            foreach (var p in parameters)
                template = template.Replace("{" + p.Key + "}", p.Value?.ToString());

            return template;
        }
    }

}
