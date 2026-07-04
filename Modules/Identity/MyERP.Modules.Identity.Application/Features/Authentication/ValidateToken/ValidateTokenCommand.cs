using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.Modules.Identity.Application.Features.Authentication.ValidateToken
{
    public sealed record ValidateTokenCommand(string Token) : IRequest<Result<bool>>;

}

// Handler بصورت ساده فقط چک می‌کند که آیا Middleware احراز هویت توکن را تایید کرده یا خیر
// اما اگر بخواهیم دستی چک کنیم، از ITokenService (در صورت داشتن متد Validate) استفاده می‌کنیم.
