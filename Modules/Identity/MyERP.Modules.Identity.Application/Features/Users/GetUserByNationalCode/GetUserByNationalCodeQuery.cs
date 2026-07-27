using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.Modules.Identity.Contracts.Features.DTOs;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserByNationalCode
{
    public sealed record GetUserByNationalCodeQuery(string NationalCode) : IQuery<UserDetailsDto>;

}
