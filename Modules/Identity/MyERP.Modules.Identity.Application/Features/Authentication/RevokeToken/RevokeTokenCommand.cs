using MediatR;
using MyERP.BuildingBlocks.Application.Results;

// این فیچر برای باطل کردن یک Refresh Token خاص (معمولاً توسط ادمین یا خود کاربر برای یک نشست خاص) استفاده می‌شود.
namespace MyERP.Modules.Identity.Application.Features.Authentication.RevokeToken
{
    public sealed record RevokeTokenCommand(string RefreshToken) : IRequest<Result>;
}
