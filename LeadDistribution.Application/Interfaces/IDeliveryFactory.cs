namespace LeadDistribution.Application.Interfaces
{
	public interface IDeliveryFactory
	{
		IDeliveryService GetService(string method);
	}
}
