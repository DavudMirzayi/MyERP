using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.Modules.Identity.Contracts.Features.DTOs;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserByMobileNumber
{
    public sealed record GetUserByMobileNumberQuery(string MobileNumber) : IQuery<UserDetailsDto>;

}
