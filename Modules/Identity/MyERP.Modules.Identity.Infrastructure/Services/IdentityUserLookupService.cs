using MediatR;
using MyERP.Modules.Identity.Application.Features.Users.GetUserByEmail;
using MyERP.Modules.Identity.Application.Features.Users.GetUserById;
using MyERP.Modules.Identity.Application.Features.Users.GetUserByMobileNumber;
using MyERP.Modules.Identity.Application.Features.Users.GetUserByNationalCode;
using MyERP.Modules.Identity.Application.Features.Users.GetUserByUserName;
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

        #region Get User By ...
        public async Task<UserDetailsDto?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var result = await _sender.Send(new GetUserByIdQuery(userId), cancellationToken);

            if (result.IsFailure || result.Value is null) return null;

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
                internalUser.UserRoles.Select(ur => new UserRoleDto(ur.Id, ur.RoleName)).ToList()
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
                internalUser.UserRoles.Select(ur => new UserRoleDto(ur.Id, ur.RoleName)).ToList()
            );
        }

        public Task<IReadOnlyCollection<UserSummaryDto>> GetAllUserAsync(CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<UserDetailsDto?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default)
        {
            var result = await _sender.Send(new GetUserByUserNameQuery(userName), cancellationToken);

            if (result.IsFailure || result.Value is null) return null;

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
                internalUser.UserRoles.Select(ur => new UserRoleDto(ur.Id, ur.RoleName)).ToList()
            );
        }

        public async Task<UserDetailsDto?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            var result = await _sender.Send(new GetUserByEmailQuery(email), cancellationToken);

            if (result.IsFailure || result.Value is null) return null;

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
                internalUser.UserRoles.Select(ur => new UserRoleDto(ur.Id, ur.RoleName)).ToList()
            );
        }

        public async Task<UserDetailsDto?> GetByMobileNumberAsync(string phone, CancellationToken cancellationToken = default)
        {
            var result = await _sender.Send(new GetUserByMobileNumberQuery(phone), cancellationToken);

            if (result.IsFailure || result.Value is null) return null;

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
                internalUser.UserRoles.Select(ur => new UserRoleDto(ur.Id, ur.RoleName)).ToList()
            );
        }

        public async Task<UserDetailsDto?> GetByNationalCodeAsync(string nationalCode, CancellationToken cancellationToken = default)
        {
            var result = await _sender.Send(new GetUserByNationalCodeQuery(nationalCode), cancellationToken);

            if (result.IsFailure || result.Value is null) return null;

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
                internalUser.UserRoles.Select(ur => new UserRoleDto(ur.Id, ur.RoleName)).ToList()
            );
        }
        #endregion

        #region Exist User By ...

        public async Task<bool> ExistsByIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var result = await _sender.Send(new GetUserByIdQuery(userId), cancellationToken);
            return result.IsSuccess && result.Value is not null;
        }

        public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            var result = await _sender.Send(new GetUserByEmailQuery(email), cancellationToken);
            return result.IsSuccess && result.Value is not null;
        }

        public async Task<bool> ExistsByMobileNumberAsync(string phone, CancellationToken cancellationToken = default)
        {
            var result = await _sender.Send(new GetUserByMobileNumberQuery(phone), cancellationToken);
            return result.IsSuccess && result.Value is not null;
        }

        public async Task<bool> ExistsByUserNameAsync(string userName, CancellationToken cancellationToken = default)
        {
            var result = await _sender.Send(new GetUserByUserNameQuery(userName), cancellationToken);
            return result.IsSuccess && result.Value is not null;
        }

        public async Task<bool> ExistsByNationalCodeAsync(string nationalCode, CancellationToken cancellationToken = default)
        {
            var result = await _sender.Send(new GetUserByNationalCodeQuery(nationalCode), cancellationToken);
            return result.IsSuccess && result.Value is not null;
        }

        #endregion

        //public async Task<bool> IsUserActiveAsync(Guid userId, CancellationToken cancellationToken = default)
        //{
        //    var result = await _sender.Send(new GetUserByIdQuery(userId), cancellationToken);
        //    return result.IsSuccess && result.Value?.Status == UserStatus.Active;
        //}


    }
}
