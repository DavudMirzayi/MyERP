using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.Modules.Identity.Contracts.Features.DTOs;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserById
{
    public sealed record GetUserByIdQuery(Guid UserId) : IQuery<UserDetailsDto>;
}
