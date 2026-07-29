using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.Modules.Identity.Contracts.Features.DTOs;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserByEmail
{
    public sealed record GetUserByEmailQuery(string Email) : IQuery<UserDetailsDto>;
}
