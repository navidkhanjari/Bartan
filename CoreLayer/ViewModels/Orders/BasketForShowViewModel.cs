namespace CoreLayer.ViewModels.Orders
{
	public class BasketForShowViewModel
	{
		public int Id { get; set; }
		public int ProductId { get; set; }
		public int OrderId { get; set; }

		public string ItemCode { get; set; }
		public string ItemName { get; set; }
		public string ItemColorName { get; set; }
		public string ItemSize { get; set; }
		public string ImageName { get; set; }
		public string ItemSlug { get; set; }
		public int ItemPrice { get; set; }
		public int ItemCount { get; set; }
		public int SumPrice { get; set; }
	}


	public enum DecreaseItemResult
	{
		Success,
		Error
	}
	public enum IncreaseItemResult
	{
		Success,
		Error,
		ProductCountUnavailable
	}
}
