using MediatR;
using Microsoft.Extensions.Logging;
using MyERP.BuildingBlocks.Application.Abstractions.Messaging;

namespace MyERP.BuildingBlocks.Application.Behaviors
{

    /// <summary>
    /// MediatR Pipeline Behavior برای مدیریت خودکار Transaction ها.
    /// فقط روی Command ها اعمال می‌شود (نه Query ها).
    /// هر Command در یک Transaction اجرا می‌شود:
    /// - موفق: Commit
    /// - خطا: Rollback خودکار توسط EF Core
    /// </summary>
    //public sealed class TransactionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    //{
    //    private readonly IUnitOfWork _unitOfWork;
    //    private readonly ILogger<TransactionBehavior<TRequest, TResponse>> _logger;

    //    public TransactionBehavior(
    //        IUnitOfWork unitOfWork,
    //        ILogger<TransactionBehavior<TRequest, TResponse>> logger)
    //    {
    //        _unitOfWork = unitOfWork;
    //        _logger = logger;
    //    }

    //    public async Task<TResponse> Handle(
    //        TRequest request,
    //        RequestHandlerDelegate<TResponse> next,
    //        CancellationToken cancellationToken)
    //    {
    //        // فقط Command ها نیاز به Transaction دارند
    //        if (request is not IBaseCommand)
    //            return await next();

    //        var requestName = typeof(TRequest).Name;
    //        _logger.LogDebug("شروع Transaction برای {CommandName}", requestName);

    //        var response = await next();

    //        await _unitOfWork.SaveChangesAsync(cancellationToken);

    //        _logger.LogDebug("Commit Transaction برای {CommandName}", requestName);

    //        return response;
    //    }
    //}

}
