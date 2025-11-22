using Microsoft.AspNetCore.Mvc;
using CoreLayer.Utilities;
using System.Linq;
using System.Threading.Tasks;

namespace UI.Areas.Admin.Controllers
{
	public class DiscountsController : BaseController
	{
		#region (Dependency Injection)
		private readonly CoreLayer.Services.Discount.IDiscountService IDiscountService;
		public DiscountsController(CoreLayer.Services.Discount.IDiscountService IDiscountService)
		{
			this.IDiscountService = IDiscountService;
		}
		#endregion

		#region (Index)
		#region (Get)
		[HttpGet("Admin/Discounts")]
		public IActionResult Index(CoreLayer.ViewModels.Filter.DiscountFilterViewModel DiscountFilterViewModel)
		{
			return View(IDiscountService.GetDiscountsByFilter(DiscountFilterViewModel));
		}
		#endregion
		#endregion

		#region (Add)
		#region (Get)
		[HttpGet("Admin/Discounts/Add")]
		public IActionResult AddDiscount()
		{
			return View();
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/Discounts/Add")]
		public async Task<IActionResult> AddDiscount(CoreLayer.ViewModels.Discount.AddDiscountViewModel AddDiscountViewModel)
		{
			CoreLayer.ViewModels.Discount.AddDiscountResult Result = await IDiscountService.AddDiscountAsync(AddDiscountViewModel);

			switch (Result)
			{
				#region (Add Discount Result)
				case CoreLayer.ViewModels.Discount.AddDiscountResult.Error:
					ErrorAlert("ثبت کد تخفیف با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Discount.AddDiscountResult.CodeIsExist:
					ErrorAlert("کد تخفیف تکراری است!");
					break;
				case CoreLayer.ViewModels.Discount.AddDiscountResult.Success:
					SuccessAlert("ثبت کد تخفیف با موفقیت انجام شد.");

					return RedirectToAction("Index");
					#endregion
			}

			return View(AddDiscountViewModel);
		}
		#endregion
		#endregion

		#region (Edit)
		#region (Get)
		[HttpGet("Admin/Discounts/Edit/{Id}")]
		public IActionResult EditDiscount(int Id)
		{
			DataLayer.Entities.Users.Discount Discount = IDiscountService.GetDiscountByIdSync(Id);

			if (Discount == null)
			{
				#region (Discount Not Found)
				return NotFound();
				#endregion
			}

			CoreLayer.ViewModels.Discount.EditDiscountViewModel EditDiscountViewModel = CoreLayer.Mappers.Discounts.DiscountMapper.DiscountMapToEditDiscountViewModel(Discount);

			if (EditDiscountViewModel.StartDate != null)
			{
				ViewData["StartDate"] = EditDiscountViewModel.StartDate.ToShamsi();
			}

			if (EditDiscountViewModel.FinishDate != null)
			{
				ViewData["FinishDate"] = EditDiscountViewModel.FinishDate.ToShamsi();
			}

			return View(EditDiscountViewModel);
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/Discounts/Edit/{Id}")]
		public async Task<IActionResult> EditDiscount(CoreLayer.ViewModels.Discount.EditDiscountViewModel EditDiscountViewModel)
		{
			CoreLayer.ViewModels.Discount.EditDiscountResult Result = await IDiscountService.EditDiscountAsync(EditDiscountViewModel);

			switch (Result)
			{
				#region (Edit Discount Result)
				case CoreLayer.ViewModels.Discount.EditDiscountResult.Error:
					ErrorAlert("ویرایش کد تخفیف با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Discount.EditDiscountResult.Success:
					SuccessAlert("ویرایش کد تخفیف با موفقیت انجام شد.");

					return RedirectToAction("Index");
					#endregion
			}

			if (EditDiscountViewModel.StartDate != null)
			{
				ViewData["StartDate"] = EditDiscountViewModel.StartDate.ToShamsi();
			}

			if (EditDiscountViewModel.FinishDate != null)
			{
				ViewData["FinishDate"] = EditDiscountViewModel.FinishDate.ToShamsi();
			}

			return View(EditDiscountViewModel);
		}
		#endregion
		#endregion

		#region (Delete)
		#region (Discount)
		[HttpPost("Admin/Discounts/Delete/{Id}")]
		public async Task<IActionResult> DeleteDiscount(int Id)
		{
			CoreLayer.ViewModels.Discount.DeleteDiscountResult Result = await IDiscountService.DeleteDiscountAsync(Id);

			switch (Result)
			{
				#region (Result)
				case CoreLayer.ViewModels.Discount.DeleteDiscountResult.Error:
					ErrorAlert("حذف کد تخفیف با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Discount.DeleteDiscountResult.CanNotRemove:
					ErrorAlert("امکان حذف وجود ندارد!");
					break;
				case CoreLayer.ViewModels.Discount.DeleteDiscountResult.Success:
					SuccessAlert("حذف کد تخفیف با موفقیت انجام شد.");
					break;
					#endregion
			}

			return RedirectToAction("Index");
		}
		#endregion
		#endregion

		#region (Detail)
		#region (Get)
		[HttpGet("Admin/Discounts/Detail/{Id}")]
		public async Task<IActionResult> DetailDiscount(int Id)
		{
			DataLayer.Entities.Users.Discount Discount = await IDiscountService.GetDiscountByIdAsync(Id);

			if (Discount == null)
			{
				return NotFound();
			}

			return View(Discount);
		}
		#endregion
		#endregion
	}
}
