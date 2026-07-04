using MyERP.BuildingBlocks.Domain.Exceptions;

namespace MyERP.Modules.Identity.Application.Exceptions
{
    /// <summary>
    /// خطای نامعتبر بودن توکن
    /// </summary>
    public sealed class InvalidTokenException : DomainException
    {
        //public InvalidTokenException(string tokenType)
        //    : base($"{tokenType} token is invalid.", "INVALID_TOKEN")
        //{
        //    Parameters.Add("TokenType", tokenType);
        //}
        public InvalidTokenException(string code, IReadOnlyDictionary<string, object?>? parameters = null) : base(code, parameters)
        {
        }
    }
}
