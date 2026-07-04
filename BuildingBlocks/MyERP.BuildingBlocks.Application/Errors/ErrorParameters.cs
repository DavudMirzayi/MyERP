using System.Collections.ObjectModel;

namespace MyERP.BuildingBlocks.Application.Errors
{
    /// <summary>
    /// Helper for creating structured error parameters.
    /// </summary>
    public static class ErrorParameters
    {
        public static IReadOnlyDictionary<string, object?> Empty { get; }
    = new ReadOnlyDictionary<string, object?>(new Dictionary<string, object?>());

        public static IReadOnlyDictionary<string, object?> Create(params (string Key, object? Value)[] values)
        {
            if (values.Length == 0)
                return Empty;

            var dictionary = new Dictionary<string, object?>(StringComparer.Ordinal);

            foreach (var (key, value) in values)
            {
                if (string.IsNullOrWhiteSpace(key) || value is null)
                    continue;

                dictionary[key] = value;
            }

            return dictionary.Count == 0
                ? Empty
                : new ReadOnlyDictionary<string, object?>(dictionary);
        }

    }
}
