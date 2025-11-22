using DataLayer.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataLayer.Entities.Product
{
	[Table("ImageGalleries", Schema = "Products")]
	public class ImageGallery : Entity
	{
		#region (Fields)
		public string ImageName { get; set; }
		#endregion

		#region (Relation)
		public int ProductId { get; set; }

		[ForeignKey("ProductId")]
		public Product Product { get; set; }
		#endregion
	}
}
