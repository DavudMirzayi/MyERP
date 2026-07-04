using MyERP.BuildingBlocks.Domain.Exceptions;

namespace MyERP.Modules.Identity.Domain.Exceptions
{
    /// <summary>
    /// خطای منقضی شدن توکن
    /// </summary>
    public sealed class TokenExpiredException : DomainException
    {
        //public TokenExpiredException(string tokenType)
        //    : base($"{tokenType} token has expired.", "TOKEN_EXPIRED")
        //{
        //    Parameters.Add("TokenType", tokenType);
        //}
        public TokenExpiredException(string code, IReadOnlyDictionary<string, object?>? parameters = null) : base(code, parameters)
        {
        }
    }
}
