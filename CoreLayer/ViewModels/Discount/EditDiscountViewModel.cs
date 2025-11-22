using System.ComponentModel.DataAnnotations;
using System;

namespace CoreLayer.ViewModels.Discount
{
	public class EditDiscountViewModel
	{
		#region (Fields)
		public int Id { get; set; }

		[Display(Name = "کد")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
		[MaxLength(50, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		public string Code { get; set; }

		[Display(Name = "درصد تخفیف")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
		[Range(1, 100, ErrorMessage = "لطفا {0} را بین 0 تا 100 وارد نمایید")]
		public int Percent { get; set; }

		[Display(Name = "تعداد قابل استفاده")]
		public int? UsableCount { get; set; }

		[Display(Name = "سقف مبلغ کسر شده")]
		public int? MaximumPrice { get; set; }

		[Display(Name = "کف میزان مبلغ سفارش")]
		public int? MinimumPrice { get; set; }

		[Display(Name = "تاریخ شروع")]
		public DateTime? StartDate { get; set; }

		[Display(Name = "تاریخ پایان")]
		public DateTime? FinishDate { get; set; }

		public string StartDateString { get; set; }
		public string FinishDateString { get; set; }
		#endregion
	}

	public enum EditDiscountResult
	{
		Error,
		Success,
		CodeIsExist
	}
}
