using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyERP.BuildingBlocks.Domain.Rules
{

    /// <summary>
    /// Represents a domain business rule that can be checked by domain entities and services.
    /// </summary>
    public interface IBusinessRule
    {
        /// <summary>
        /// Stable, language-neutral error code.
        /// </summary>
        string Code { get; }

        /// <summary>
        /// Default technical message used for logs and fallback scenarios.
        /// This is not necessarily the final localized user-facing message.
        /// </summary>
        string Message { get; }

        /// <summary>
        /// Indicates whether the rule is broken.
        /// </summary>
        bool IsBroken();

        /// <summary>
        /// Optional parameters used for localization and diagnostics.
        /// </summary>
        IReadOnlyDictionary<string, object?> Parameters { get; }
    }

}
