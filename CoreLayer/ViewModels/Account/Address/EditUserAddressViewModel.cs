using System.ComponentModel.DataAnnotations;

namespace CoreLayer.ViewModels.Account.Address
{
	public class EditUserAddressViewModel
	{
		#region (Fields)
		public int Id { get; set; }

		public int UserId { get; set; }

		[Display(Name = "نام استان")]
		[MaxLength(50, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public string Shire { get; set; }

		[Display(Name = "نام شهر")]
		[MaxLength(50, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public string City { get; set; }

		[Display(Name = "آدرس کامل")]
		[MaxLength(500, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public string Detail { get; set; }

		[Display(Name = "شماره موبایل")]
		[MaxLength(11, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		[RegularExpression(@"^(?:0|98|\+98|\+980|0098|098|00980)?(9\d{9})$", ErrorMessage = "شماره وارد شده معتبر نمی باشد!")]
		public string Mobile { get; set; }

		[Display(Name = "کد پستی")]
		[MaxLength(10, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد!")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public string PostalCode { get; set; }

		public bool Active { get; set; }

        public bool FromCheckouts { get; set; } = false;
        public int? OrderId { get; set; }
        #endregion
    }

	public enum EditUserAddressResult
	{
		Error,
		Success
	}
}

