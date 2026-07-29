using MyERP.BuildingBlocks.Application.Abstractions.Messaging;

namespace MyERP.Modules.Identity.Application.Features.Users.IsUserActive
{
    public sealed record IsUserActiveQuery(Guid UserId) : IQuery<bool>;
}
