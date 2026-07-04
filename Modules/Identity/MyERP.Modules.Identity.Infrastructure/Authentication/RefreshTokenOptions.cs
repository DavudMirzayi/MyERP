namespace MyERP.Modules.Identity.Infrastructure.Authentication
{
    public sealed class RefreshTokenOptions
    {
        public int LifetimeDays { get; init; } = 30;

        public int SizeBytes { get; init; } = 64;

        public string TokenHashPepper { get; init; } = default!;
    }

}
