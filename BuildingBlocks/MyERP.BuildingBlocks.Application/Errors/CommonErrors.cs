namespace MyERP.BuildingBlocks.Application.Errors
{

    /// <summary>
    /// Common application errors shared across modules.
    /// </summary>
    public static class CommonErrors
    {
        public static AppError Unexpected() =>
            AppError.Unexpected(code: "System.UnexpectedError", defaultMessage: "An unexpected error occurred.");

        public static AppError OperationCancelled() =>
            AppError.Failure(code: "System.OperationCancelled", defaultMessage: "The operation was cancelled.");

        public static AppError InvalidRequest() =>
            AppError.Validation(code: "System.InvalidRequest", defaultMessage: "The request is invalid.");

        public static AppError ConcurrencyConflict(string? entityName = null, string? entityId = null) =>
            AppError.Conflict(code: "System.ConcurrencyConflict", defaultMessage: "The record was modified by another transaction.",
                parameters: ErrorParameters.Create(("EntityName", entityName), ("EntityId", entityId)));

        public static AppError Forbidden(string? permission = null) =>
            AppError.Forbidden(code: "System.Forbidden", defaultMessage: "You do not have permission to perform this operation.",
                parameters: ErrorParameters.Create(("Permission", permission)));

        public static AppError Unauthorized() =>
            AppError.Unauthorized(code: "System.Unauthorized", defaultMessage: "Authentication is required.");

        public static AppError ResourceNotFound(string resourceName, string resourceId) =>
            AppError.NotFound(code: "System.ResourceNotFound", defaultMessage: "The requested resource was not found.",
                parameters: ErrorParameters.Create(("ResourceName", resourceName), ("ResourceId", resourceId)));

        public static AppError DuplicateValue(string fieldName, object? value) =>
            AppError.Conflict(code: "System.DuplicateValue", defaultMessage: "The specified value already exists.",
                parameters: ErrorParameters.Create(("FieldName", fieldName), ("Value", value)));

        public static AppError InvalidState(string entityName, string entityId, string? state = null) =>
            AppError.Conflict(code: "System.InvalidState", defaultMessage: "The entity is not in a valid state for this operation.",
                parameters: ErrorParameters.Create(("EntityName", entityName), ("EntityId", entityId), ("State", state)));

        public static AppError ExternalServiceUnavailable(string serviceName) =>
            AppError.Failure(code: "System.ExternalServiceUnavailable", defaultMessage: "External service is unavailable.", parameters: ErrorParameters.Create(("ServiceName", serviceName)));

        public static AppError TenantNotFound(string? tenantId = null) =>
            AppError.NotFound(code: "System.TenantNotFound", defaultMessage: "Tenant was not found.", parameters: ErrorParameters.Create(("TenantId", tenantId)));

        public static AppError TenantInactive(string? tenantId = null) =>
            AppError.Forbidden(code: "System.TenantInactive", defaultMessage: "Tenant is inactive.", parameters: ErrorParameters.Create(("TenantId", tenantId)));
    }

}
