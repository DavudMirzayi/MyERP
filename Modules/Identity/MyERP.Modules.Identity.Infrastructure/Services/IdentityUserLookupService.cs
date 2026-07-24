using MediatR;
using MyERP.Modules.Identity.Application.Features.Users.GetUserById;
using MyERP.Modules.Identity.Contracts.Abstractions;
using MyERP.Modules.Identity.Contracts.Features.DTOs;

namespace MyERP.Modules.Identity.Infrastructure.Services
{
    internal sealed class IdentityUserLookupService : IIdentityUserLookupService
    {
        private readonly ISender _sender;

        public IdentityUserLookupService(ISender sender)
        {
            _sender = sender;
        }

        public async Task<UserSummaryDto?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            // پیاده‌سازی متد خلاصه کاربر با نقشه دادن به DTO مربوط به Contracts
            // می‌توان از سرویس‌های خواندن مستقیم یا همان مدیتور با نگاشت متفاوت استفاده کرد
            var result = await _sender.Send(new GetUserByIdQuery(userId), cancellationToken);

            if (result.IsFailure || result.Value is null) return null;

            var internalUser = result.Value;
            return new UserSummaryDto(
                internalUser.UserId,
                internalUser.TenantId,
                internalUser.FullName,
                internalUser.Email,
                internalUser.UserName,
                internalUser.Status,
                internalUser.EmailConfirmed,
                internalUser.PhoneConfirmed
            );
        }

        public async Task<UserDetailsDto?> GetUserDetailsByIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            // ارسال Query داخلی با استفاده از MediatR
            var result = await _sender.Send(new GetUserByIdQuery(userId), cancellationToken);

            if (result.IsFailure || result.Value is null)
                return null;

            // نگاشت خروجی داخلی لایه Application به ساختار عمومی Contracts
            var internalUser = result.Value;
            return new UserDetailsDto(
                internalUser.UserId,
                internalUser.TenantId,
                internalUser.FirstName,
                internalUser.LastName,
                internalUser.FullName,
                internalUser.Email,
                internalUser.PhoneNumber,
                internalUser.NationalCode,
                internalUser.UserName,
                internalUser.Status,
                internalUser.EmailConfirmed,
                internalUser.PhoneConfirmed,
                internalUser.Roles
            );
        }

        public async Task<bool> ExistsByIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var result = await _sender.Send(new GetUserByIdQuery(userId), cancellationToken);
            return result.IsSuccess && result.Value is not null;
        }

        public async Task<bool> IsUserActiveAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var result = await _sender.Send(new GetUserByIdQuery(userId), cancellationToken);
            return result.IsSuccess && result.Value?.Status == "Active";
        }

    }
}
