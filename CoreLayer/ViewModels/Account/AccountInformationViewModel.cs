using System.ComponentModel.DataAnnotations;

namespace CoreLayer.ViewModels.Account
{
	public class AccountInformationViewModel
	{
		#region (Fields)
		public string UserName { get; set; }

		public string Password { get; set; }

		[Display(Name = "نام")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public string Name { get; set; }

		[Display(Name = "نام خانوادگی")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public string Family { get; set; }

		[EmailAddress(ErrorMessage = "ایمیل وارد شده معتبر نمی باشد")]
		[Display(Name = "ایمیل")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public string Email { get; set; }

		[Display(Name = "شماره موبایل")]
		[MaxLength(11, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		[RegularExpression(@"^(?:0|98|\+98|\+980|0098|098|00980)?(9\d{9})$", ErrorMessage = "شماره وارد شده معتبر نمی باشد!")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public string Mobile { get; set; }
		#endregion
	}

	public enum AccountInformationResult
	{
		Error,
		Success,
		EmailExist,
		MobileExist,
	}
}
