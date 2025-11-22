using System.ComponentModel.DataAnnotations;

namespace CoreLayer.ViewModels.Orders
{
	public class EditOrderViewModel
	{
		#region (Fields)
		public int OrderId { get; set; }

		[Display(Name = "نام کاربری")]
		[MaxLength(50, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public string UserName { get; set; }

		[Display(Name = "کد رهگیری")]
		[MaxLength(100, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		public string TrackingCode { get; set; }

		[Display(Name = "پرداخت شده")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public bool Finally { get; set; }

		[Display(Name = "مجموع سفارش")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public int Sum { get; set; }

		[Display(Name = "وضعیت")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public DataLayer.Entities.Orders.OrderType Type { get; set; }
		#endregion
	}

	public enum EditOrderResult
	{
		Error,
		Success,
	}
}
