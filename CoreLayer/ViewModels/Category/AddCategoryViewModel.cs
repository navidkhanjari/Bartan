using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace CoreLayer.ViewModels.Category
{
	public class AddCategoryViewModel
	{
		#region (Fields)
		[Display(Name = "نام")]
		[MaxLength(50, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public string Name { get; set; }

        [Display(Name = "تصویر")]
        [Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
        public IFormFile ImageName { get; set; }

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
	public enum AddCategoryResult
	{
		Error,
		Success,
		Exist
	}

}
