using System;
using System.ComponentModel.DataAnnotations;

namespace CoreLayer.ViewModels.Product
{
	public class DetailProductForShow
	{
		#region (Fields)
		public int Id { get; set; }
		public int SubCategoryId { get; set; }
		public string Title { get; set; }
		public string ShortDescription { get; set; }
		public string Description { get; set; }
        public string Features { get; set; }

        public string ImageName { get; set; }
		public string ImageName2 { get; set; }
        public string Code { get; set; }
		public string Slug { get; set; }
		public int Price { get; set; }
		public int OffPrice { get; set; }
		public bool SpecialSell { get; set; }
		public bool Off { get; set; }
		public int SellCount { get; set; }
		public int Visit { get; set; }
		public DateTime CreatedDate { get; set; }

		#region (Seo Data)
		public string MetaTitle { get; set; }
		public string MetaDescription { get; set; }
		public string MetaKeyWords { get; set; }
		#endregion
		#endregion
	}
}
