using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace UI.Areas.Admin.Controllers
{
	public class AjaxController : Controller
	{
		#region (Dependency Injection)
		private readonly CoreLayer.Services.Category.ICategoryService ICategoryService;
		private readonly CoreLayer.Services.Product.IProductService IProductService;

		public AjaxController(CoreLayer.Services.Category.ICategoryService ICategoryService, CoreLayer.Services.Product.IProductService IProductService)
		{
			this.ICategoryService = ICategoryService;
			this.IProductService = IProductService;
		}
		#endregion

		#region (Get Sub Categories By Category Id)
		[HttpPost("Admin/GetSubCategories")]
		public IActionResult GetSubCategories(int CategoryId)
		{
			List<DataLayer.Entities.Categories.SubCategory> SubCategories = ICategoryService.GetSubCategorieSync(CategoryId);

			var FillSubCategories = SubCategories.Select(S => new { id = S.Id, name = S.Name }).ToList();

			return Json(new { status = "success", FillSubCategories });
		}
		#endregion

		#region (Get Collers Name By Product Code)
		[HttpPost("Ajax/GetSizes")]
		public IActionResult GetSizes(string Code, string ColorName)
		{
			List<string> SizesFromColor = IProductService.GetSizesOfProductFromColorSync(Code, ColorName);

			var Sizes = SizesFromColor.ToArray();

			return Json(new { status = "success", Sizes });
		}
		#endregion
	}
}
