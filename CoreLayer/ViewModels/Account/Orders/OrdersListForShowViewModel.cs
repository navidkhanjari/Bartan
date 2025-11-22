using System;

namespace CoreLayer.ViewModels.Account.Orders
{
	public class OrdersListForShowViewModel
	{
		#region (Fields)
		public int Id { get; set; }
		public int UserId { get; set; }
		public int Sum { get; set; }
		public bool Finally { get; set; }
		public DataLayer.Entities.Orders.OrderType Type { get; set; }
		public DateTime CreatedDate { get; set; }
		#endregion
	}
}
