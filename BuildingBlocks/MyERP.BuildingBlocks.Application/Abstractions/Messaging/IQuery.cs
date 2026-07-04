using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.BuildingBlocks.Application.Abstractions.Messaging
{

    /// <summary>
    /// مارکر اینترفیس برای Query ها.
    /// Query ها فقط داده می‌خوانند و وضعیت سیستم را تغییر نمی‌دهند (Read Operations).
    /// نام‌گذاری: GetOrderByIdQuery, GetOrdersPagedQuery
    /// </summary>

    //public interface IQuery<TResponse> : IRequest<Result<TResponse>>
    //{
    //}

    public interface IQuery<TResponse> : IRequest<TResponse>
    {
    }
}
