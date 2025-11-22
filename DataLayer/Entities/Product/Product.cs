using DataLayer.Entities.Categories;
using DataLayer.Entities.Orders;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataLayer.Entities.Product
{
	[Table("Products", Schema = "Products")]
	public class Product : Entity
	{
		#region (Fields)
		[Required]
		public string Title { get; set; }
		public string ImageName { get; set; }
		public string ImageName2 { get; set; }

        [Required]
        public string ShortDescription { get; set; }

        [Required]
		public string Description { get; set; }

        [Required]
		
		//ی جدولمیزاری تو ادیتور بعدش لود میشه
        public string Features { get; set; }

        [Required]
		public string Code { get; set; }

		[Required]
		public string Slug { get; set; }

		[Required]
		public int Price { get; set; }
		public int OffPrice { get; set; }
		public bool SpecialSell { get; set; }
		public bool Off { get; set; }

		public int SellCount { get; set; }

		public int Visit { get; set; }

		public bool Available { get; set; }

		public Type ProductType { get; set; }

		#region (Seo Data)
		public string MetaTitle { get; set; }
		public string MetaDescription { get; set; }
		public string MetaKeyWords { get; set; }
		#endregion
		#endregion

		#region (Relation)
		public int SubCategoryId { get; set; }

		[ForeignKey("SubCategoryId")]
		public SubCategory SubCategory { get; set; }

		public ICollection<ImageGallery> ImageGallery { get; set; }
		public ICollection<OrderDetail> OrderDetails { get; set; }
		public ICollection<ProductSub> ProductSubs { get; set; }
		#endregion

		#region (Methods)
		public Product()
		{
			ImageGallery = new List<ImageGallery>();
			OrderDetails = new List<OrderDetail>();
			ProductSubs = new List<ProductSub>();
		}
		#endregion
	}
}
