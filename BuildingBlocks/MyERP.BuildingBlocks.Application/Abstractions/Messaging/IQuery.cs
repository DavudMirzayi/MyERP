using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.BuildingBlocks.Application.Abstractions.Messaging
{

    /// <summary>
    /// Marker Interface برای Query‌ها.
    /// Query‌ها فقط داده می‌خوانند و سیستم را تغییر نمی‌دهند (CQRS).
    /// </summary>
    /// <typeparam name="TResponse">نوع داده‌ای که Query برمی‌گرداند</typeparam>
    public interface IQuery<TResponse> : IRequest<Result<TResponse>>;
}
