using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace CoreLayer.ViewModels.Slider
{
	public class AddSliderViewModel
	{
		#region (Fields)
		[Display(Name = "تصویر")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
		public IFormFile Image { get; set; }

		[Display(Name = "فعال")]
		public bool Active { get; set; }

		[Display(Name = "متن")]
		public string Text { get; set; }

        [Display(Name = "زیرعنوان")]
        public string SubTitle { get; set; }


        [Display(Name = "آلت تصویر")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
		public string ImageAlt { get; set; }

		[Display(Name = "لینک")]
		public string Link { get; set; }

		[Display(Name = "نوع اسلایدر")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
		public DataLayer.Entities.Sliders.Type Type { get; set; }
		#endregion
	}
	public enum AddSliderResult
	{
		Error,
		Success,
	}
}
