using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.BuildingBlocks.Application.Abstractions.Messaging
{
    /// <summary>
    /// اینترفیس Command بدون مقدار بازگشتی (فقط Result موفق/ناموفق).
    /// </summary>
    public interface ICommand : IRequest<Result>, IBaseCommand;

    /// <summary>
    /// Marker Interface برای دستوراتی که در صورت موفقیت یک مقدار از نوع TResponse برمی‌گردانند.
    /// </summary>
    /// <typeparam name="TResponse">نوع مقدار بازگشتی</typeparam>
    public interface ICommand<TResponse> : IRequest<Result<TResponse>>, IBaseCommand;

}
