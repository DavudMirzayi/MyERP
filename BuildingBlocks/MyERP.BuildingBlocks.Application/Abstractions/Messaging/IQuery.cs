using MediatR;
using MyERP.BuildingBlocks.Application.Results;

/// <summary>
/// Marker Interface برای Query‌ها.
/// Query‌ها فقط داده می‌خوانند و سیستم را تغییر نمی‌دهند (CQRS).
/// </summary>
/// <typeparam name="TResponse">نوع داده‌ای که Query برمی‌گرداند</typeparam>
namespace MyERP.BuildingBlocks.Application.Abstractions.Messaging
{
    public interface IQuery<TResponse> : IRequest<Result<TResponse>>;
}
