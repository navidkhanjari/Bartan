using System.IO;

namespace CoreLayer.Utilities
{
	public class FilePath
	{
		#region (Product)
		public static readonly string ProductImageThumbPath = "/images/products/thumb/";
		public static readonly string ProductImageThumbUploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products/thumb/");

		public static readonly string ProductImagePath = "/images/products/origin/";
		public static readonly string ProductImageUploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products/origin/");
		#endregion

		#region (Product Image Gallery)
		public static readonly string ProductImageGalleryThumbPath = "/images/products/galleries/thumb/";
		public static readonly string ProductImageGalleryThumbUploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products/galleries/thumb/");

		public static readonly string ProductImageGalleryPath = "/images/products/galleries/origin/";
		public static readonly string ProductImageGalleryUploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products/galleries/origin/");
		#endregion

		#region (Slider)
		public static readonly string SliderImageThumbPath = "/images/sliders/thumb/";
		public static readonly string SliderImageThumbUploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/sliders/thumb/");

		public static readonly string SliderImagePath = "/images/sliders/origin/";
		public static readonly string SliderImageUploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/sliders/origin/");
		#endregion

		#region (Banner)
		public static readonly string BannerImageThumbPath = "/images/banners/thumb/";
		public static readonly string BannerImageThumbUploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/banners/thumb/");

		public static readonly string BannerImagePath = "/images/banners/origin/";
		public static readonly string BannerImageUploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/banners/origin/");
        #endregion

        #region (Category)
        public static readonly string CategoryImageThumbPath = "/images/categories/thumb/";
        public static readonly string CategoryImageThumbUploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/categories/thumb/");
        public static readonly string CategoryImagePath = "/images/categories/origin/";
        public static readonly string CategoryImageUploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/categories/origin/");
        public static readonly string CategoryContentImage = "/images/categories/content/";
        public static readonly string CategoryContentImageUploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/categories/content/");
        #endregion

        #region (Post)
        public static readonly string PostImageThumbPath = "/images/posts/thumb/";
		public static readonly string PostImageThumbUploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/posts/thumb/");

		public static readonly string PostImagePath = "/images/posts/origin/";
		public static readonly string PostImageUploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/posts/origin/");

		public static readonly string PostContentImage = "/images/posts/content/";
		public static readonly string PostContentImageUploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/posts/content/");
		#endregion
	}
}
