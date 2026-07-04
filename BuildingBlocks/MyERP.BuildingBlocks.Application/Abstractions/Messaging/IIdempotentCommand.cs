namespace MyERP.BuildingBlocks.Application.Abstractions.Messaging
{
	public interface IIdempotentCommand
	{
		Guid RequestId { get; }
	}

}
