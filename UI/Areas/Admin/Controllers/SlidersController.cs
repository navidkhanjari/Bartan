using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace UI.Areas.Admin.Controllers
{
	public class SlidersController : BaseController
	{
		#region (Dependency Injection)
		private readonly CoreLayer.Services.Slider.ISliderService ISliderService;
		public SlidersController(CoreLayer.Services.Slider.ISliderService ISliderService)
		{
			this.ISliderService = ISliderService;
		}
		#endregion

		#region (Index)
		#region (Get)
		[HttpGet("Admin/Sliders")]
		public async Task<IActionResult> Index()
		{
			List<DataLayer.Entities.Sliders.Slider> Sliders = await ISliderService.GetSlidersAsync();

			return View(Sliders);
		}
		#endregion
		#endregion

		#region (Add)
		#region (Get)
		[HttpGet("Admin/Sliders/Add")]
		public IActionResult AddSlider()
		{
			return View();
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/Sliders/Add")]
		public async Task<IActionResult> AddSlider(CoreLayer.ViewModels.Slider.AddSliderViewModel AddSliderViewModel)
		{
			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(AddSliderViewModel);
				#endregion
			}

			CoreLayer.ViewModels.Slider.AddSliderResult Result = await ISliderService.AddSliderAsync(AddSliderViewModel);

			switch (Result)
			{
				#region (Add Slider Result)
				case CoreLayer.ViewModels.Slider.AddSliderResult.Error:
					ErrorAlert("ثبت اسلایدر با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Slider.AddSliderResult.Success:
					SuccessAlert("ثبت اسلایدر با موفقیت انجام شد.");

					return RedirectToAction("Index");
					#endregion
			}

			return View(AddSliderViewModel);
		}
		#endregion
		#endregion

		#region (Edit)
		#region (Get)
		[HttpGet("Admin/Sliders/Edit/{Id}")]
		public IActionResult EditSlider(int Id)
		{
			DataLayer.Entities.Sliders.Slider Slider = ISliderService.GetSliderByIdSync(Id);

			if (Slider == null)
			{
				#region (Slider Not Found)
				return NotFound();
				#endregion
			}

			CoreLayer.ViewModels.Slider.EditSliderViewModel EditSliderViewModel = CoreLayer.Mappers.Sliders.SliderMapper.SliderMapToEditSliderViewModel(Slider);

			return View(EditSliderViewModel);
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/Sliders/Edit/{Id}")]
		public async Task<IActionResult> EditSlider(CoreLayer.ViewModels.Slider.EditSliderViewModel EditSliderViewModel)
		{
			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(EditSliderViewModel);
				#endregion
			}

			CoreLayer.ViewModels.Slider.EditSliderResult Result = await ISliderService.EditSliderAsync(EditSliderViewModel);

			switch (Result)
			{
				#region (Edit Slider Result)
				case CoreLayer.ViewModels.Slider.EditSliderResult.Error:
					ErrorAlert("ویرایش اسلایدر با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Slider.EditSliderResult.Success:
					SuccessAlert("ویرایش اسلایدر با موفقیت انجام شد.");

					return RedirectToAction("Index");
					#endregion
			}

			return View(EditSliderViewModel);
		}
		#endregion
		#endregion

		#region (Delete)
		#region (Post)
		[HttpPost("Admin/Sliders/Delete/{Id}")]
		public async Task<IActionResult> DeleteSlider(int Id)
		{
			CoreLayer.ViewModels.Slider.DeleteSliderResult Result = await ISliderService.DeleteSliderAsync(Id);

			switch (Result)
			{
				#region (Result)
				case CoreLayer.ViewModels.Slider.DeleteSliderResult.Error:
					ErrorAlert("حذف اسلایدر با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Slider.DeleteSliderResult.NotFound:
					ErrorAlert("اسلایدری یافت نشد!");
					break;
				case CoreLayer.ViewModels.Slider.DeleteSliderResult.Actived:
					ErrorAlert("امکان حذف اسلایدر فعال وجود ندارد!");
					break;
				case CoreLayer.ViewModels.Slider.DeleteSliderResult.Success:
					SuccessAlert("حذف اسلایدر با موفقیت انجام شد.");
					break;
					#endregion
			}

			return RedirectToAction("Index");
		}
		#endregion
		#endregion

		#region (Detail)
		#region (Get)
		[HttpGet("Admin/Sliders/Detail/{Id}")]
		public async Task<IActionResult> DetailSlider(int Id)
		{
			DataLayer.Entities.Sliders.Slider Slider = await ISliderService.GetSliderByIdAsync(Id);

			if (Slider == null)
			{
				return NotFound();
			}

			return View(Slider);
		}
		#endregion
		#endregion

		#region (Active)
		#region (Post)
		[HttpPost("Admin/Sliders/Active/{Id}")]
		public async Task<IActionResult> ActiveSlider(int Id)
		{
			CoreLayer.ViewModels.Slider.ActiveSliderResult Result = await ISliderService.ActiveSliderAsync(Id);

			switch (Result)
			{
				#region (Active Result)
				case CoreLayer.ViewModels.Slider.ActiveSliderResult.NotFound:
					ErrorAlert("اسلایدری یافت نشد!");
					break;
				case CoreLayer.ViewModels.Slider.ActiveSliderResult.Error:
					ErrorAlert("فعالسازی اسلایدر با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Slider.ActiveSliderResult.Success:
					SuccessAlert("فعالسازی اسلایدر با موفقیت انجام شد.");
					return RedirectToAction("DetailSlider", new { Id });
					#endregion
			}

			return RedirectToAction("Index");
		}
		#endregion
		#endregion

		#region (Deactive)
		#region (Post)
		[HttpPost("Admin/Sliders/Deactive/{Id}")]
		public async Task<IActionResult> DeactiveSlider(int Id)
		{
			CoreLayer.ViewModels.Slider.DeactiveSliderResult Result = await ISliderService.DeactiveSliderAsync(Id);

			switch (Result)
			{
				#region (Deactive Result)
				case CoreLayer.ViewModels.Slider.DeactiveSliderResult.NotFound:
					ErrorAlert("اسلایدری یافت نشد!");
					break;
				case CoreLayer.ViewModels.Slider.DeactiveSliderResult.Error:
					ErrorAlert("غیرفعالسازی اسلایدر با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Slider.DeactiveSliderResult.Success:
					SuccessAlert("غیرفعالسازی اسلایدر با موفقیت انجام شد.");
					return RedirectToAction("DetailSlider", new { Id });
					#endregion
			}

			return RedirectToAction("Index");
		}
		#endregion
		#endregion
	}
}
