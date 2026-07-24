namespace MyERP.Modules.Identity.Application.Features.Users.GetUserById
{
    public interface IGetUserByIdReadService
    {
        Task<GetUserByIdQueryResponse?> GetAsync(Guid userId, CancellationToken cancellationToken = default);
    }
}
