using MyERP.BuildingBlocks.Application.Abstractions.Normalization;

namespace MyERP.BuildingBlocks.Infrastructure.Normalization
{
    internal class EmailNormalizer : IEmailNormalizer
    {
        public string NormalizeEmail(string email)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(email);
            return email.Trim().ToLowerInvariant();
        }
    }

}
