using MyERP.Modules.Identity.Application.Models.Authentication;

namespace MyERP.Modules.Identity.Application.Abstractions.Security
{
    public interface IPasswordHasher
    {
        string HashPassword(string password);

        PasswordVerificationResult VerifyPassword(string hashedPassword, string providedPassword);
    }
}
