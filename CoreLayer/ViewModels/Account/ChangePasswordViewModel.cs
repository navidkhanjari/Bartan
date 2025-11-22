using System.ComponentModel.DataAnnotations;

namespace CoreLayer.ViewModels.Account
{
	public class ChangePasswordViewModel
	{
		#region (Fields)
		public string UserName { get; set; }

		[Display(Name = "کلمه عبور فعلی")]
		[MaxLength(50, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		[DataType(DataType.Password)]
		public string OldPassword { get; set; }

		[Display(Name = "کلمه عبور جدید")]
		[MaxLength(50, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		[DataType(DataType.Password)]
		public string NewPassword { get; set; }

		[Display(Name = "تکرار کلمه عبور جدید")]
		[MaxLength(50, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		[DataType(DataType.Password)]
		[Compare("NewPassword", ErrorMessage = "کلمه های عبور مغایرت دارند!")]
		public string ConfirmNewPassword { get; set; }
		#endregion
	}

	public enum ChangePasswordResult
	{
		WrongPassword,
		Error,
		Success
	}
}
