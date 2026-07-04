namespace MyERP.BuildingBlocks.Domain.Exceptions
{

    /// <summary>
    /// زمانی پرتاب می‌شود که کاربر احراز هویت شده اما دسترسی لازم را ندارد.
    /// در API Layer به HTTP 403 تبدیل می‌شود.
    /// </summary>
    public sealed class ForbiddenException : ApplicationException
    {
        public ForbiddenException()
            : base("شما دسترسی لازم برای انجام این عملیات را ندارید.") { }

        public ForbiddenException(string message)
            : base(message) { }

        /// <summary>
        /// ساخت Exception با ذکر Permission مورد نیاز.
        /// </summary>
        public ForbiddenException(string requiredPermission, string context)
            : base($"دسترسی '{requiredPermission}' برای '{context}' مورد نیاز است.") { }
    }

}
