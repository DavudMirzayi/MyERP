using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyERP.BuildingBlocks.Domain.Enumerations
{
	public abstract class Enumeration
	{
		public int Id { get; }

		public string Name { get; }

		protected Enumeration(int id, string name)
		{
			Id = id;
			Name = name;
		}

		public override string ToString()
			=> Name;
	}

}
