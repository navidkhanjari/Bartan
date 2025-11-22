using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace CoreLayer.ViewModels.Product
{
	public class AddProductImageGalleryViewModel
	{
		#region (Fields)
		public int ProductId { get; set; }

		[Display(Name = "تصویر")]
		[Required(ErrorMessage = "لطفا {0} را وارد نمایید!")]
		public IFormFileCollection Image { get; set; }
		#endregion
	}

	public enum AddProductImageGalleryResult
	{
		Success,
		Error
	}
}

