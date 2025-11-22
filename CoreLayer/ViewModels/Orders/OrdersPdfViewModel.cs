using System;
using System.Collections.Generic;

namespace CoreLayer.ViewModels.Orders
{
	public class OrdersPdfViewModel
	{
		public int OrderId { get; set; }

		public DateTime CreatedDate { get; set; }
		public DateTime SetupTheDocument { get; set; }

		public int OffPrice { get; set; }
		public int OrderSum { get; set; }

		public List<OrderDetailsViewModel> OrderDetails { get; set; }

		public string Name { get; set; }
		public string Family { get; set; }
		public string Mobile { get; set; }
	}

	public class OrderDetailsViewModel
	{
		public string ItemName { get; set; }
		public int ItemCount { get; set; }
		public int ItemPrice { get; set; }
		public int ItemSumPrice { get; set; }
	}
}
