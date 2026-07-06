using MyERP.Modules.Identity.Application.Abstractions.Security;
using MyERP.Modules.Identity.Application.Models.Authentication;
using System.Security.Cryptography;

namespace MyERP.Modules.Identity.Infrastructure.Authentication
{
    public sealed class PasswordHasher : IPasswordHasher
    {
        private const int Iterations = 210000;
        private const int SaltSize = 16;
        private const int KeySize = 32;

        public string HashPassword(string password)
        {
            var salt = RandomNumberGenerator.GetBytes(SaltSize);

            var key = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                KeySize);

            var result = new byte[1 + SaltSize + KeySize];

            result[0] = 1; // version
            Buffer.BlockCopy(salt, 0, result, 1, SaltSize);
            Buffer.BlockCopy(key, 0, result, 1 + SaltSize, KeySize);

            return Convert.ToBase64String(result);
        }

        public bool NeedsRehash(string hash)
        {
            throw new NotImplementedException();
        }

        public PasswordVerificationResult VerifyPassword(string hashedPassword, string providedPassword)
        {
            var decoded = Convert.FromBase64String(hashedPassword);

            var version = decoded[0];

            if (version != 1)
                return PasswordVerificationResult.Failed;

            var salt = new byte[SaltSize];
            Buffer.BlockCopy(decoded, 1, salt, 0, SaltSize);

            var storedKey = new byte[KeySize];
            Buffer.BlockCopy(decoded, 1 + SaltSize, storedKey, 0, KeySize);

            var computedKey = Rfc2898DeriveBytes.Pbkdf2(
                providedPassword,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                KeySize);

            if (!CryptographicOperations.FixedTimeEquals(storedKey, computedKey))
                return PasswordVerificationResult.Failed;

            return PasswordVerificationResult.Success;
        }
    }
}
