using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyERP.BuildingBlocks.Domain.Tenancy
{
	public interface ITenantScoped
	{
		Guid TenantId { get; }
	}
}
