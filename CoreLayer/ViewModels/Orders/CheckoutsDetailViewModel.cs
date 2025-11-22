namespace CoreLayer.ViewModels.Orders
{
	public class CheckoutsDetailViewModel
	{
		#region (Fields)
		public int OrderId { get; set; }

		public bool ActiveAddress { get; set; }

		public string Shire { get; set; }
		public string City { get; set; }
		public string Detail { get; set; }
		public string Mobile { get; set; }
		public string PostalCode { get; set; }

		public string FullName { get; set; }

		public int Sum { get; set; }
		public int OffPrice { get; set; }
		public bool UseDiscountCode { get; set; }

		public int SumAndOffPrice { get; set; }

		public DataLayer.Entities.Orders.ShippingType ShippingType { get; set; }
		public string Description { get; set; }
		#endregion
	}
}
