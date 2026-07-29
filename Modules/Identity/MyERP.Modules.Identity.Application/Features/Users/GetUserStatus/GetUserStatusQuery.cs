using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.Modules.Identity.Contracts.Features.DTOs;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserStatus
{
    public sealed record GetUserStatusQuery(Guid UserId) : IQuery<UserStatusInfoDto>;

}
