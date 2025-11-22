namespace CoreLayer.ViewModels.Orders
{
	public enum TrackOrderResult
	{
		Error,
		NotFound,
		NotPay,
		WaitConfirmed,
		Confirmed,
		Collecting,
		Sending,
		Sent,
		Returned
	}
}
