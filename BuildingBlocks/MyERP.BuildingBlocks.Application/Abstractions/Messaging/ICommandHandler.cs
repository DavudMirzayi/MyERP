using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.BuildingBlocks.Application.Abstractions.Messaging
{
    /// <summary>
    /// Handler برای دستوراتی که بدون مقدار بازگشتی هستند (فقط موفقیت یا شکست).
    /// </summary>
    /// <typeparam name="TCommand">نوع دستور — باید ICommand را پیاده‌سازی کند</typeparam>
    public interface ICommandHandler<TCommand> : IRequestHandler<TCommand, Result> where TCommand : ICommand;

    // public interface ICommandHandler<TCommand> : IRequestHandler<TCommand, Result> where TCommand : ICommand;


    /// <summary>
    /// اینترفیس برای Handler های Command با مقدار بازگشتی.
    /// ICommandHandler<TCommand, TResponse> برای Commandهایی که داده برمی‌گردونن
    /// </summary>
    public interface ICommandHandler<TCommand, TResponse> : IRequestHandler<TCommand, Result<TResponse>> where TCommand : ICommand<TResponse>;


}
