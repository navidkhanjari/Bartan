using System.ComponentModel.DataAnnotations;

namespace CoreLayer.ViewModels.Category.SubCategory
{
	public class EditSubCategoryViewModel
	{
		#region (Fields)
		public int SubCategoryId { get; set; }
		public int CategoryId { get; set; }

		[Display(Name = "نام")]
		[MaxLength(50, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public string Name { get; set; }

		public string MetaTitle { get; set; }
		public string MetaDescription { get; set; }
		public string MetaKeyWords { get; set; }
		#endregion
	}
	public enum EditSubCategoryResult
	{
		Error,
		Success,
		Exist
	}
}
