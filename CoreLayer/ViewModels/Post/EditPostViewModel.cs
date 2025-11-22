using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace CoreLayer.ViewModels.Post
{
	public class EditPostViewModel
	{
		#region (Fields)
		public int Id { get; set; }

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
		public IFormFile NewImage { get; set; }

		public string ImageName { get; set; }

		public string MetaTitle { get; set; }
		public string MetaDescription { get; set; }
		public string MetaKeyWords { get; set; }
		#endregion
	}

	public enum EditPostResult
	{
		Success,
		Error,
		SlugIsExist,
		NotFound
	}
}
