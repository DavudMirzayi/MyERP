using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.Modules.Identity.Contracts.Features.DTOs;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserByUserName
{
    public sealed record GetUserByUserNameQuery(string UserName) : IQuery<UserDetailsDto>;
}
