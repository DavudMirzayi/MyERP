using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.BuildingBlocks.Application.Abstractions.Messaging
{
    /// <summary>
    /// اینترفیس برای Handler های Command بدون مقدار بازگشتی.
    /// </summary>
    public interface ICommandHandler<TCommand> : IRequestHandler<TCommand, Result> where TCommand : ICommand
    {
    }

    /// <summary>
    /// اینترفیس برای Handler های Command با مقدار بازگشتی.
    /// </summary>
    public interface ICommandHandler<TCommand, TResponse> : IRequestHandler<TCommand, Result<TResponse>> where TCommand : ICommand<TResponse>
    {
    }

}
