using MyERP.BuildingBlocks.Application.Abstractions.Messaging;

// استفاده از IQuery برای استانداردسازی خروجی با Result

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserById
{
    public sealed record GetUserByIdQuery(Guid UserId) : IQuery<GetUserByIdQueryResponse>;
}
