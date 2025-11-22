using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace CoreLayer.ViewModels.Banner
{
	public class AddBannerViewModel
	{
		#region (Fields)
		[Display(Name = "تصویر")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
		public IFormFile Image { get; set; }

		[Display(Name = "آلت تصویر")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
		public string ImageAlt { get; set; }

		[Display(Name = "فعال")]
		public bool Active { get; set; }

		[Display(Name = "متن")]
		public string Text { get; set; }

		[Display(Name = "موقعیت بنر")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
		public DataLayer.Entities.Banners.Position Position { get; set; }

		[Display(Name = "لینک")]
		public string Link { get; set; }
		#endregion
	}
	public enum AddBannerResult
	{
		Success,
		Error
	}
}
