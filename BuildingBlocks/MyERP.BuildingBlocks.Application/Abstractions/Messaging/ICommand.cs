using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.BuildingBlocks.Application.Abstractions.Messaging
{
    /// <summary>
    /// اینترفیس Command بدون مقدار بازگشتی (فقط Result موفق/ناموفق).
    /// </summary>
    public interface ICommand : IRequest<Result>, IBaseCommand;

    /// <summary>
    /// اینترفیس Command با مقدار بازگشتی.
    /// مثال: CreateProductCommand که Id محصول جدید را برمی‌گرداند.
    /// </summary>
    public interface ICommand<TResponse> : IRequest<Result<TResponse>>, IBaseCommand;

    ///// <summary>
    ///// مارکر اینترفیس برای Command های بدون مقدار بازگشتی.
    ///// Command ها وضعیت سیستم را تغییر می‌دهند (Write Operations).
    ///// نام‌گذاری: CreateOrderCommand, CancelPaymentCommand
    ///// </summary>
    //public interface ICommand : IRequest
    //{
    //}

    //   /// <summary>
    //   /// مارکر اینترفیس برای Command هایی که یک مقدار برمی‌گردانند.
    //   /// مثال: CreateOrderCommand که Id سفارش جدید را برمی‌گرداند.
    //   /// </summary>
    //   public interface ICommand<TResponse> : IRequest<TResponse>
    //{
    //}


}
