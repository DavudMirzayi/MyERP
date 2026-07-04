namespace MyERP.BuildingBlocks.Application.Errors
{

    /// <summary>
    /// Represents an error after localization has been applied.
    /// Used by API responses.
    /// </summary>
    public sealed record LocalizedError(string Code, ErrorType Type, string Title, string Detail, IReadOnlyDictionary<string, object?> Parameters, IReadOnlyDictionary<string, object?> Metadata);
}
