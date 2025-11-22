using System;

namespace CoreLayer.ViewModels.Post
{
	public class DetailPostForShow
	{
		#region (Fields)

		public string Title { get; set; }
		public string Description { get; set; }
		public string ShortDescription { get; set; }
		public string Slug { get; set; }
		public string ImageName { get; set; }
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
