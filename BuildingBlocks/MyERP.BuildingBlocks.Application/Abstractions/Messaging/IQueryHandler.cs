using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.BuildingBlocks.Application.Abstractions.Messaging
{
    /// <summary>
    /// اینترفیس برای Handler های Query.
    /// </summary>
    //   public interface IQueryHandler<TQuery, TResponse> : IRequestHandler<TQuery, TResponse> 	where TQuery : IQuery<TResponse>
    //{
    //}
    public interface IQueryHandler<TQuery, TResponse> : IRequestHandler<TQuery, Result<TResponse>> where TQuery : IQuery<TResponse>;

}
