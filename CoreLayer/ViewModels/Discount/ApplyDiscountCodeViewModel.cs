using System.ComponentModel.DataAnnotations;

namespace CoreLayer.ViewModels.Discount
{
	public class ApplyDiscountCodeViewModel
	{
		public int OrderId { get; set; }
		public string UserName { get; set; }

		[Display(Name = "کد تخفیف")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
		public string DiscountCode { get; set; }
	}

	public enum ApplyDiscountCodeResult
	{
		Success,
		Error,
		NotExist,
		UsedByCurrentUser,
		FinishUsableCount,
		UsageDateHasNotStarted,
		UsageDateFinished,
		MinimumPriceError,
		UseDiscountBefore
	}
}
