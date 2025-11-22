using System;

namespace CoreLayer.ViewModels.Filter
{
	public class OrderFilterViewModel : Paging.Paging<DataLayer.Entities.Orders.Order>
	{
		#region (Fields)
		public string Mobile { get; set; }
		public string UserName { get; set; }
		public string Name { get; set; }
		public string Family { get; set; }

		public int? OrderId { get; set; }
		public bool? Finally { get; set; }
		public DataLayer.Entities.Orders.OrderType? Type { get; set; }
		public DateTime? CreatedDateFrom { get; set; }
		public DateTime? CreatedDateTo { get; set; }
		public bool FindAll { get; set; }
		#endregion
	}
}
