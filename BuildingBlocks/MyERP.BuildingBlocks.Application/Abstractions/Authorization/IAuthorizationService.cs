namespace MyERP.BuildingBlocks.Application.Abstractions.Authorization
{
	public interface IAuthorizationService
	{
		Task<bool> AuthorizeAsync(string policy, 	CancellationToken cancellationToken);
	}

}
