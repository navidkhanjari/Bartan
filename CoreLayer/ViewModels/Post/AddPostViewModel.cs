using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace CoreLayer.ViewModels.Post
{
	public class AddPostViewModel
	{
		#region (Fields)
		[Display(Name = "عنوان")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
		[MaxLength(100, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		public string Title { get; set; }

		[Display(Name = "Slug(Url)")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
		public string Slug { get; set; }

		[Display(Name = "توضیح کوتاه")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
		[MaxLength(250, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		public string ShortDescription { get; set; }

		[Display(Name = "متن")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
		public string Description { get; set; }

		[Display(Name = "تصویر")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
		public IFormFile Image { get; set; }


		#region (Seo Data)
		[Display(Name = "MetaTitle")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public string MetaTitle { get; set; }

		[Display(Name = "MetaDescription")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public string MetaDescription { get; set; }

		[Display(Name = "MetaKeyWords")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public string MetaKeyWords { get; set; }
		#endregion
		#endregion
	}

	public enum AddPostResult
	{
		Success,
		Error,
		SlugIsExist
	}
}
