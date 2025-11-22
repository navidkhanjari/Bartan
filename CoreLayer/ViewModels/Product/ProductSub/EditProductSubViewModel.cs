using System.ComponentModel.DataAnnotations;

namespace CoreLayer.ViewModels.Product.ProductSub
{
	public class EditProductSubViewModel
	{
		#region (Fields)
		public int Id { get; set; }
		public int ProductId { get; set; }

		[Display(Name = "تعداد")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public int Count { get; set; }

		[Display(Name = "کد رنگ")]
		public string ColorCode { get; set; }

		[Display(Name = "رنگ")]
		public string ColorName { get; set; }

		[Display(Name = "سایز")]
		public int NumericSize { get; set; }

		[Display(Name = "سایز")]
		public DataLayer.Entities.Product.Sizing Size { get; set; }
		#endregion
	}
	public enum EditProductSubResult
	{
		ProductSubNotExist,
		Success,
		Error
	}
}
