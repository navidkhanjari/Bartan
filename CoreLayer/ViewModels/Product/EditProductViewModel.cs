using Microsoft.AspNetCore.Http;
using DataLayer.Entities.Product;
using System.ComponentModel.DataAnnotations;

namespace CoreLayer.ViewModels.Product
{
	public class EditProductViewModel
	{
		#region (Fields)
		public int Id { get; set; }
		public int CategoryId { get; set; }
		public string CategoryName { get; set; }

		[Display(Name = "زیر دسته")]
		public int SubCategoryId { get; set; }
		public string SubCategoryName { get; set; }

		[Display(Name = "عنوان")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public string Title { get; set; }


        [Display(Name = "توضیح کوتاه")]
        [Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
        public string ShortDescription { get; set; }


        [Display(Name = "توضیحات")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public string Description { get; set; }


        [Display(Name = "مشخصات محصول")]
        [Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
        public string Features { get; set; }

        [Display(Name = "تصویر")]
		public string ImageName { get; set; }

		[Display(Name = "تصویر جدید")]
		public IFormFile? NewImage { get; set; }


        [Display(Name = "تصویر 2")]
        public string ImageName2 { get; set; }

        [Display(Name = "تصویر 2 جدید")]
        public IFormFile? NewImage2 { get; set; }

        [Display(Name = "Slug(Url)")]
		public string Slug { get; set; }

		[Display(Name = "کد")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public string Code { get; set; }

		[Display(Name = "قیمت")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public int Price { get; set; }

		[Display(Name = "قیمت با احتساب تخفیف")]
		public int OffPrice { get; set; }

		[Display(Name = "فروش ویژه")]
		public bool SpecialSell { get; set; }

		[Display(Name = "تخفیف دارد")]
		public bool Off { get; set; }

		[Display(Name = "موجودی کالا")]
		public bool Available { get; set; }

		[Display(Name = "نوع محصول")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public DataLayer.Entities.Product.Type ProductType { get; set; }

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

	public enum EditProductResult
	{
		SlugExist,
		CodeExist,
		Success,
		Error
	}
}
