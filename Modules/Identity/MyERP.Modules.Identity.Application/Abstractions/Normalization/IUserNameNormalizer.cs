namespace MyERP.Modules.Identity.Application.Abstractions.Normalization
{
    public interface IUserNameNormalizer
    {
        string Normalize(string userName);
    }
}
