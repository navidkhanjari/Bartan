using System.ComponentModel.DataAnnotations;

namespace CoreLayer.ViewModels.Account
{
	public class LoginViewModel
	{
		#region (Fields)
		[Display(Name = "شماره موبایل")]
		[MaxLength(11, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		[RegularExpression(@"^(?:0|98|\+98|\+980|0098|098|00980)?(9\d{9})$", ErrorMessage = "{0} وارد شده معتبر نمی باشد!")]
		[Required(ErrorMessage = "لطفا {0} خود را وارد نمایید!")]
		public required string Mobile { get; set; }


		[Display(Name = "کد یکبار مصرف")]
		[MaxLength(4, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		public string? OneTimeUseCode { get; set; }


		public bool RememberMe { get; set; }
		#endregion
	}
	public enum LoginUserResult
	{
		Success,
		Error,
		UserRegisteredAndSmsSended,
		UserAlreadyRegisteredAndSmsSended,
		UserNotActivated, 
		SmsCodeIsWrong,
		SmsCodeIsOutDated
    }
}
