using DataLayer.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataLayer.Entities.Orders
{
	[Table("Orders", Schema = "Orders")]
	public class Order : Entity
	{
		#region (Fields)
		[Required]
		public int Sum { get; set; }

		[Required]
		public bool Finally { get; set; }

		[Required]
		public OrderType Type { get; set; }

		[MaxLength(500)]
		public string Description { get; set; }

		[MaxLength(100)]
		public string TrackingCode { get; set; }

		public bool UseDiscoutCode { get; set; }
		public int OffPrice { get; set; }
		public ShippingType ShippingType { get; set; }
		#endregion

		#region (Relation)
		public int UserId { get; set; }
		[ForeignKey("UserId")]
		public Users.User User { get; set; }

		public ICollection<OrderDetail> OrderDetails { get; set; }
		#endregion

		#region (Methods)
		public Order()
		{
			OrderDetails = new List<OrderDetail>();
		}
		#endregion
	}
}
