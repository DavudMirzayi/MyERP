
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using MyERP.BuildingBlocks.Application.Abstractions.Identity;
using MyERP.BuildingBlocks.Domain.Abstractions;

namespace MyERP.BuildingBlocks.Infrastructure.Persistence.Interceptors
{

	public sealed class AuditSaveChangesInterceptor : SaveChangesInterceptor
	{
		private readonly ICurrentUser _currentUser;

		public AuditSaveChangesInterceptor(ICurrentUser currentUser)
		{
			_currentUser = currentUser;
		}

		public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData,  InterceptionResult<int> result, CancellationToken cancellationToken = default)
		{
			var context = eventData.Context;

			if (context is null)
			{
				return base.SavingChangesAsync(eventData, result, cancellationToken);
			}

			var entries = context.ChangeTracker.Entries<IAuditable>();

			foreach (var entry in entries)
			{
				if (entry.State == EntityState.Added)
				{
					entry.Entity.CreatedAtUtc = DateTime.UtcNow;
					entry.Entity.CreatedBy = _currentUser.UserId;
				}
				else if (entry.State == EntityState.Modified)
				{
					entry.Entity.UpdatedAtUtc = DateTime.UtcNow;
					entry.Entity.UpdatedBy = _currentUser.UserId;
				}
			}

			return base.SavingChangesAsync(eventData, result, cancellationToken);
		}
	}


}
