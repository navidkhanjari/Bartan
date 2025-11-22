using System.ComponentModel.DataAnnotations;

namespace CoreLayer.ViewModels.Account
{
	public class AddUserViewModel
	{
		#region (Fields)
		[Display(Name = "نام")]
		[MaxLength(50, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		public string Name { get; set; }

		[Display(Name = "نام خانوادگی")]
		[MaxLength(50, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		public string Family { get; set; }

		[Display(Name = "نام کاربری")]
		[MaxLength(50, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		[RegularExpression("^[a-zA-z]{2,}\\d*$", ErrorMessage = "نام کاربری وارد شده معتبر نمی باشد!")]
		public string UserName { get; set; }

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

		[Display(Name = "ایمیل")]
		[MaxLength(100, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		[EmailAddress(ErrorMessage = "ایمیل وارد شده معتبر نمی باشد!")]
		public string Email { get; set; }

		[Display(Name = "شماره موبایل")]
		[MaxLength(11, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		[RegularExpression(@"^(?:0|98|\+98|\+980|0098|098|00980)?(9\d{9})$", ErrorMessage = "شماره وارد شده معتبر نمی باشد!")]
		public string Mobile { get; set; }

		[Display(Name = "نوع کاربر")]
		public DataLayer.Entities.Users.UserType Type { get; set; }
		#endregion
	}

	public enum AddUserResult
	{
		Error,
		Success,
		UserNameExist,
		MobileExist,
		EmailExist
	}
}
