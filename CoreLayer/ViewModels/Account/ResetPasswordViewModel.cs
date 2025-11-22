using System.ComponentModel.DataAnnotations;

namespace CoreLayer.ViewModels.Account
{
	public class ResetPasswordViewModel
	{
		#region (Fields)
		public string ActiveCode { get; set; }

		[Display(Name = "کلمه عبور")]
		[MaxLength(50, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		[DataType(DataType.Password)]
		public string Password { get; set; }

		[Display(Name = "تکرار کلمه عبور")]
		[MaxLength(50, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		[DataType(DataType.Password)]
		[Compare("Password", ErrorMessage = "کلمه های عبور مغایرت دارند!")]
		public string ConfirmPassword { get; set; }
		#endregion
	}

	public enum ResetPasswordResult
	{
		Success,
		Error
	}
}
