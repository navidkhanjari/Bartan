using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace UI.Areas.Admin.Controllers
{
	public class BannersController : BaseController
	{
		#region (Dependency Injection)
		private readonly CoreLayer.Services.Banner.IBannerService IBannerService;
		public BannersController(CoreLayer.Services.Banner.IBannerService IBannerService)
		{
			this.IBannerService = IBannerService;
		}
		#endregion

		#region (Index)
		#region (Get)
		[HttpGet("Admin/Banners")]
		public async Task<IActionResult> Index()
		{
			List<DataLayer.Entities.Banners.Banner> Banners = await IBannerService.GetBannersAsync();

			return View(Banners);
		}
		#endregion
		#endregion

		#region (Add)
		#region (Get)
		[HttpGet("Admin/Banners/Add")]
		public IActionResult AddBanner()
		{
			return View();
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/Banners/Add")]
		public async Task<IActionResult> AddBanner(CoreLayer.ViewModels.Banner.AddBannerViewModel AddBannerViewModel)
		{
			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(AddBannerViewModel);
				#endregion
			}

			CoreLayer.ViewModels.Banner.AddBannerResult Result = await IBannerService.AddBannerAsync(AddBannerViewModel);

			switch (Result)
			{
				#region (Add Banner Result)
				case CoreLayer.ViewModels.Banner.AddBannerResult.Error:
					ErrorAlert("ثبت بنر با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Banner.AddBannerResult.Success:
					SuccessAlert("ثبت بنر با موفقیت انجام شد.");

					return RedirectToAction("Index");
					#endregion
			}

			return View(AddBannerViewModel);
		}
		#endregion
		#endregion

		#region (Edit)
		#region (Get)
		[HttpGet("Admin/Banners/Edit/{Id}")]
		public IActionResult EditBanner(int Id)
		{
			DataLayer.Entities.Banners.Banner Banner = IBannerService.GetBannerByIdSync(Id);

			if (Banner == null)
			{
				#region (Banner Not Found)
				return NotFound();
				#endregion
			}

			CoreLayer.ViewModels.Banner.EditBannerViewModel EditBannerViewModel = CoreLayer.Mappers.Banners.BannerMapper.BannerMapToEditBannerViewModel(Banner);

			return View(EditBannerViewModel);
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/Banners/Edit/{Id}")]
		public async Task<IActionResult> EditBanner(CoreLayer.ViewModels.Banner.EditBannerViewModel EditBannerViewModel)
		{
			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(EditBannerViewModel);
				#endregion
			}

			CoreLayer.ViewModels.Banner.EditBannerResult Result = await IBannerService.EditBannerAsync(EditBannerViewModel);

			switch (Result)
			{
				#region (Edit Banner Result)
				case CoreLayer.ViewModels.Banner.EditBannerResult.Error:
					ErrorAlert("ویرایش بنر با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Banner.EditBannerResult.Success:
					SuccessAlert("ویرایش بنر با موفقیت انجام شد.");

					return RedirectToAction("Index");
					#endregion
			}

			return View(EditBannerViewModel);
		}
		#endregion
		#endregion

		#region (Delete)
		#region (Post)
		[HttpPost("Admin/Banners/Delete/{Id}")]
		public async Task<IActionResult> DeleteBanner(int Id)
		{
			CoreLayer.ViewModels.Banner.DeleteBannerResult Result = await IBannerService.DeleteBannerAsync(Id);

			switch (Result)
			{
				#region (Result)
				case CoreLayer.ViewModels.Banner.DeleteBannerResult.Error:
					ErrorAlert("حذف بنر با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Banner.DeleteBannerResult.NotFound:
					ErrorAlert("بنری یافت نشد!");
					break;
				case CoreLayer.ViewModels.Banner.DeleteBannerResult.Actived:
					ErrorAlert("امکان حذف بنر فعال وجود ندارد!");
					break;
				case CoreLayer.ViewModels.Banner.DeleteBannerResult.Success:
					SuccessAlert("حذف بنر با موفقیت انجام شد.");
					break;
					#endregion
			}

			return RedirectToAction("Index");
		}
		#endregion
		#endregion

		#region (Detail)
		#region (Get)
		[HttpGet("Admin/Banners/Detail/{Id}")]
		public async Task<IActionResult> DetailBanner(int Id)
		{
			DataLayer.Entities.Banners.Banner Banner = await IBannerService.GetBannerByIdAsync(Id);

			if (Banner == null)
			{
				return NotFound();
			}

			return View(Banner);
		}
		#endregion
		#endregion

		#region (Active)
		#region (Post)
		[HttpPost("Admin/Banners/Active/{Id}")]
		public async Task<IActionResult> ActiveBanner(int Id)
		{
			CoreLayer.ViewModels.Banner.ActiveBannerResult Result = await IBannerService.ActiveBannerAsync(Id);

			switch (Result)
			{
				#region (Active Result)
				case CoreLayer.ViewModels.Banner.ActiveBannerResult.NotFound:
					ErrorAlert("بنری یافت نشد!");
					break;
				case CoreLayer.ViewModels.Banner.ActiveBannerResult.Error:
					ErrorAlert("فعالسازی بنر با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Banner.ActiveBannerResult.Success:
					SuccessAlert("فعالسازی بنر با موفقیت انجام شد.");
					return RedirectToAction("DetailBanner", new { Id });
					#endregion
			}

			return RedirectToAction("Index");
		}
		#endregion
		#endregion

		#region (Deactive)
		#region (Post)
		[HttpPost("Admin/Banners/Deactive/{Id}")]
		public async Task<IActionResult> DeactiveBanner(int Id)
		{
			CoreLayer.ViewModels.Banner.DeactiveBannerResult Result = await IBannerService.DeactiveBannerAsync(Id);

			switch (Result)
			{
				#region (Deactive Result)
				case CoreLayer.ViewModels.Banner.DeactiveBannerResult.NotFound:
					ErrorAlert("بنری یافت نشد!");
					break;
				case CoreLayer.ViewModels.Banner.DeactiveBannerResult.Error:
					ErrorAlert("غیرفعالسازی بنر با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Banner.DeactiveBannerResult.Success:
					SuccessAlert("غیرفعالسازی بنر با موفقیت انجام شد.");
					return RedirectToAction("DetailBanner", new { Id });
					#endregion
			}

			return RedirectToAction("Index");
		}
		#endregion
		#endregion
	}
}
