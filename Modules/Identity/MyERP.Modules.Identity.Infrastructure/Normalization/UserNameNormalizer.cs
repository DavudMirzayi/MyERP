using MyERP.Modules.Identity.Application.Abstractions.Normalization;

namespace MyERP.Modules.Identity.Infrastructure.Normalization
{
    internal class UserNameNormalizer : IUserNameNormalizer
    {
        public string Normalize(string userName)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(userName);
            return userName.Trim();
        }
    }
}
