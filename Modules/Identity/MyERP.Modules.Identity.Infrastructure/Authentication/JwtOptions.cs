namespace MyERP.Modules.Identity.Infrastructure.Authentication
{
    public sealed class JwtOptions
    {
        public string Issuer { get; init; } = default!;
        public string Audience { get; init; } = default!;
        public string SigningKey { get; init; } = default!;

        public int AccessTokenLifetimeMinutes { get; init; } = 15;

        public bool IncludeRoles { get; init; } = true;

        public int ClockSkewSeconds { get; init; } = 30;
    }

}
