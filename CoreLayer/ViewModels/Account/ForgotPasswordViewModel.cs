using System.ComponentModel.DataAnnotations;

namespace CoreLayer.ViewModels.Account
{
	public class ForgotPasswordViewModel
	{
		#region (Fields)
		[Display(Name = "شماره موبایل")]
		[MaxLength(11, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		[RegularExpression(@"^(?:0|98|\+98|\+980|0098|098|00980)?(9\d{9})$", ErrorMessage = "شماره وارد شده معتبر نمی باشد!")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public string Mobile { get; set; }
		#endregion
	}

	public enum ForgotPasswordResult
	{
		NotExist,
		EmailNotExist,
		Success,
		Error
	}
}
