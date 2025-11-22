using DataLayer.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataLayer.Entities.Product
{
	[Table("ProductSubs", Schema = "Products")]
	public class ProductSub : Entity
	{
		#region (Fields)
		[Required]
		public string Code { get; set; }

		[Required]
		public int Count { get; set; }

		public string ColorCode { get; set; }
		public string ColorName { get; set; }

		public int NumericSize { get; set; }

		public Sizing Size { get; set; }
		#endregion

		#region (Realtion)
		public int ProductId { get; set; }

		[ForeignKey("ProductId")]
		public Product Product { get; set; }
		#endregion
	}
}
