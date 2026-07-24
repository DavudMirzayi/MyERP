using MediatR;
using MyERP.BuildingBlocks.Application.Results;
/// <summary>
/// Handler برای دستوراتی که بدون مقدار بازگشتی هستند (فقط موفقیت یا شکست).
/// </summary>
/// <typeparam name="TCommand">نوع دستور — باید ICommand را پیاده‌سازی کند</typeparam>
/// 
namespace MyERP.BuildingBlocks.Application.Abstractions.Messaging
{
    public interface ICommandHandler<TCommand> : IRequestHandler<TCommand, Result> where TCommand : ICommand;

    public interface ICommandHandler<TCommand, TResponse> : IRequestHandler<TCommand, Result<TResponse>> where TCommand : ICommand<TResponse>;

}