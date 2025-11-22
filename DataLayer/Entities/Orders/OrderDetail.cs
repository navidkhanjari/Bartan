using DataLayer.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataLayer.Entities.Orders
{
	[Table("OrderDetails", Schema = "Orders")]
	public class OrderDetail : Entity
	{
		#region (Fields)
		public int ItemCount { get; set; }
		public int ItemPrice { get; set; }
		public string ItemCode { get; set; }
		public string ItemDetail { get; set; }
		public string ItemColorName { get; set; }
		public string ItemName { get; set; }
		public string ItemImageName { get; set; }
		public string ItemSlug { get; set; }
		#endregion

		#region (Relation)
		public int ProductId { get; set; }

		[ForeignKey("ProductId")]
		public Product.Product Product { get; set; }

		public int OrderId { get; set; }

		[ForeignKey("OrderId")]
		public Order Order { get; set; }
		#endregion
	}
}
