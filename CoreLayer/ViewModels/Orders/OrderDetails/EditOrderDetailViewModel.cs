using System.ComponentModel.DataAnnotations;

namespace CoreLayer.ViewModels.Orders.OrderDetails
{
	public class EditOrderDetailViewModel
	{
		#region (Fields)
		public int Id { get; set; }

		public int OrderId { get; set; }

		[Display(Name = "تعداد محصول")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public int ItemCount { get; set; }

		[Display(Name = "قیمت محصول")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public int ItemPrice { get; set; }

		[Display(Name = "کد محصول")]
		[MaxLength(50, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public string ItemCode { get; set; }

		[Display(Name = "جزئیات سفارش")]
		[MaxLength(50, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public string ItemDetail { get; set; }

		[Display(Name = "رنگ محصول")]
		[MaxLength(50, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public string ItemColorName { get; set; }
		#endregion
	}

	public enum EditOrderDetailResult
	{
		Error,
		Success,
		ProductNotFound,
	}
}
