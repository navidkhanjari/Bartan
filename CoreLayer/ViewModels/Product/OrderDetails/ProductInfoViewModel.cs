namespace CoreLayer.ViewModels.Product.OrderDetails
{
	public class ProductInfoViewModel
	{
		#region (Fields)
		public int Id { get; set; }
		public string Slug { get; set; }
		public string Code { get; set; }
		public string ColorName { get; set; }
		public int Count { get; set; }
		public string Sizing { get; set; }
		public DataLayer.Entities.Product.Sizing Size { get; set; }
		#endregion
	}
}
