using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace UI.Areas.Admin.Controllers
{
	public class CategoriesController : BaseController
	{
		#region (Dependency Injection)
		private readonly CoreLayer.Services.Category.ICategoryService ICategoryService;
		public CategoriesController(CoreLayer.Services.Category.ICategoryService ICategoryService)
		{
			this.ICategoryService = ICategoryService;
		}
		#endregion

		#region (Category)
		#region (Index)
		#region (Get)
		[HttpGet("Admin/Categories")]
		public async Task<IActionResult> Index()
		{
			List<DataLayer.Entities.Categories.Category> Categories = await ICategoryService.GetCategoriesAsync();

			return View(Categories);
		}
		#endregion
		#endregion

		#region (Add)
		#region (Get)
		[HttpGet("Admin/Categories/Add")]
		public IActionResult AddCategory()
		{
			return View();
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/Categories/Add")]
		public async Task<IActionResult> AddCategory(CoreLayer.ViewModels.Category.AddCategoryViewModel AddCategoryViewModel)
		{
			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(AddCategoryViewModel);
				#endregion
			}

			CoreLayer.ViewModels.Category.AddCategoryResult Result = await ICategoryService.AddCategoryAsync(AddCategoryViewModel);

			switch (Result)
			{
				#region (Add Category Result)
				case CoreLayer.ViewModels.Category.AddCategoryResult.Error:
					ErrorAlert("ثبت دسته بندی با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Category.AddCategoryResult.Exist:
					ErrorAlert("نام دسته بندی تکراری است!");
					break;
				case CoreLayer.ViewModels.Category.AddCategoryResult.Success:
					SuccessAlert("ثبت دسته بندی با موفقیت انجام شد.");

					return RedirectToAction("Index");
					#endregion
			}

			return View(AddCategoryViewModel);
		}
		#endregion
		#endregion

		#region (Edit)
		#region (Get)
		[HttpGet("Admin/Categories/Edit/{Id}")]
		public IActionResult EditCategory(int Id)
		{
			DataLayer.Entities.Categories.Category Category = ICategoryService.GetCategoryByIdSync(Id);

			if (Category == null)
			{
				return NotFound();
			}

			CoreLayer.ViewModels.Category.EditCategoryViewModel EditCategoryViewModel = CoreLayer.Mappers.Categories.CategoryMapper.CategoryMapToEditCategoryViewModel(Category);

			return View(EditCategoryViewModel);
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/Categories/Edit/{Id}")]
		public async Task<IActionResult> EditCategory(CoreLayer.ViewModels.Category.EditCategoryViewModel EditCategoryViewModel)
		{
			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(EditCategoryViewModel);
				#endregion
			}

			CoreLayer.ViewModels.Category.EditCategoryResult Result = await ICategoryService.EditCategoryAsync(EditCategoryViewModel);

			switch (Result)
			{
				#region (Edit Category Result)
				case CoreLayer.ViewModels.Category.EditCategoryResult.Error:
					ErrorAlert("ویرایش دسته بندی با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Category.EditCategoryResult.Exist:
					ErrorAlert("نام دسته بندی تکراری است!");
					break;
				case CoreLayer.ViewModels.Category.EditCategoryResult.Success:
					SuccessAlert("ویرایش دسته بندی با موفقیت انجام شد.");

					return RedirectToAction("Index");
					#endregion
			}

			return View(EditCategoryViewModel);
		}
		#endregion
		#endregion

		#region (Remove)
		#region (Post)
		[HttpPost("Admin/Categories/Remove/{Id}")]
		public async Task<IActionResult> RemoveCategory(int Id)
		{
			CoreLayer.ViewModels.Category.RemoveCategoryResult RemoveCategoryResult = await ICategoryService.RemoveCategoryAsync(Id);

			switch (RemoveCategoryResult)
			{
				#region (Remove Result)
				case CoreLayer.ViewModels.Category.RemoveCategoryResult.CategoryNotFound:
					ErrorAlert("دسته بندی یافت نشد!");
					break;
				case CoreLayer.ViewModels.Category.RemoveCategoryResult.Error:
					ErrorAlert("حذف دسته بندی با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Category.RemoveCategoryResult.CanNotRemove:
					ErrorAlert("امکان حذف دسته بندی وجود ندارد");
					break;
				case CoreLayer.ViewModels.Category.RemoveCategoryResult.Success:
					SuccessAlert("حذف دسته بندی با موفقیت انجام شد.");

					return RedirectToAction("DetailCategory", new { Id });
					#endregion
			}

			return RedirectToAction("Index");
		}
		#endregion
		#endregion

		#region (Delete)
		#region (Post)
		[HttpPost("Admin/Categories/Delete/{Id}")]
		public async Task<IActionResult> DeleteCategory(int Id)
		{
			CoreLayer.ViewModels.Category.DeleteCategoryResult DeleteCategoryResult = await ICategoryService.DeleteCategoryAsync(Id);

			switch (DeleteCategoryResult)
			{
				#region (Delete Result)
				case CoreLayer.ViewModels.Category.DeleteCategoryResult.CategoryNotFound:
					ErrorAlert("دسته بندی یافت نشد!");
					break;
				case CoreLayer.ViewModels.Category.DeleteCategoryResult.Error:
					ErrorAlert("حذف دسته بندی با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Category.DeleteCategoryResult.CanNotRemove:
					ErrorAlert("امکان حذف دسته بندی وجود ندارد");
					break;
				case CoreLayer.ViewModels.Category.DeleteCategoryResult.Success:
					SuccessAlert("حذف دسته بندی با موفقیت انجام شد.");

					return RedirectToAction("Index");
					#endregion
			}

			return RedirectToAction("Index");
		}
		#endregion
		#endregion

		#region (Restore)
		#region (Post)
		[HttpPost("Admin/Categories/Restore/{Id}")]
		public async Task<IActionResult> RestoreCategory(int Id)
		{
			CoreLayer.ViewModels.Category.RestoreCategoryResult RestoreCategoryResult = await ICategoryService.RestoreCategoryAsync(Id);

			switch (RestoreCategoryResult)
			{
				#region (Restore Result)
				case CoreLayer.ViewModels.Category.RestoreCategoryResult.CategoryNotFound:
					ErrorAlert("دسته بندی یافت نشد!");
					break;
				case CoreLayer.ViewModels.Category.RestoreCategoryResult.Error:
					ErrorAlert("حذف دسته بندی با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Category.RestoreCategoryResult.Success:
					SuccessAlert("حذف دسته بندی با موفقیت انجام شد.");

					return RedirectToAction("DetailCategory", new { Id });
					#endregion
			}

			return RedirectToAction("Index");
		}
		#endregion
		#endregion

		#region (Detail)
		#region (Get)
		[HttpGet("Admin/Categories/Detail/{Id}")]
		public async Task<IActionResult> DetailCategory(int Id)
		{
			DataLayer.Entities.Categories.Category Category = await ICategoryService.GetCategoryDetailAsync(Id);

			if (Category == null)
			{
				return NotFound();
			}

			return View(Category);
		}
		#endregion
		#endregion
		#endregion

		#region (Sub Categories)
		#region (Index)
		#region (Get)
		[HttpGet("Admin/SubCategories/{CategoryId}")]
		public async Task<IActionResult> IndexSubCategories(int CategoryId)
		{
			List<DataLayer.Entities.Categories.SubCategory> SubCategory = await ICategoryService.GetSubCategoriesAsync(CategoryId);

			ViewBag.CategoryId = CategoryId;

			return View(SubCategory);
		}
		#endregion
		#endregion

		#region (Add)
		#region (Get)
		[HttpGet("Admin/SubCategories/Add/{CategoryId}")]
		public IActionResult AddSubCategory(int CategoryId)
		{
			ViewBag.CategoryId = CategoryId;

			ViewBag.CategoryName = ICategoryService.GetCategoryName(CategoryId);

			return View();
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/SubCategories/Add/{CategoryId}")]
		public async Task<IActionResult> AddSubCategory(CoreLayer.ViewModels.Category.SubCategory.AddSubCategoryViewModel AddSubCategoryViewModel)
		{
			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(AddSubCategoryViewModel);
				#endregion
			}

			CoreLayer.ViewModels.Category.SubCategory.AddSubCategoryResult Result = await ICategoryService.AddSubCategoryAsync(AddSubCategoryViewModel);

			switch (Result)
			{
				#region (Add Sub Category Result)
				case CoreLayer.ViewModels.Category.SubCategory.AddSubCategoryResult.Error:
					ErrorAlert("ثبت زیر دسته بندی با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Category.SubCategory.AddSubCategoryResult.Exist:
					ErrorAlert("نام زیر دسته بندی تکراری است!");
					break;
				case CoreLayer.ViewModels.Category.SubCategory.AddSubCategoryResult.Success:
					SuccessAlert("ثبت زیر دسته بندی با موفقیت انجام شد.");

					return RedirectToAction("Index");
					#endregion
			}

			return View(AddSubCategoryViewModel);
		}
		#endregion
		#endregion

		#region (Edit)
		#region (Get)
		[HttpGet("Admin/SubCategories/Edit/{Id}")]
		public IActionResult EditSubCategory(int Id)
		{
			DataLayer.Entities.Categories.SubCategory SubCategory = ICategoryService.GetSubCategoryByIdSync(Id);

			if (SubCategory == null)
			{
				return NotFound();
			}

			CoreLayer.ViewModels.Category.SubCategory.EditSubCategoryViewModel EditSubCategoryViewModel = CoreLayer.Mappers.Categories.CategoryMapper.SubCategoryMapToEditSubCategoryViewModel(SubCategory);

			return View(EditSubCategoryViewModel);
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/SubCategories/Edit/{Id}")]
		public async Task<IActionResult> EditSubCategory(CoreLayer.ViewModels.Category.SubCategory.EditSubCategoryViewModel EditSubCategoryViewModel)
		{
			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(EditSubCategoryViewModel);
				#endregion
			}

			CoreLayer.ViewModels.Category.SubCategory.EditSubCategoryResult Result = await ICategoryService.EditSubCategoryAsync(EditSubCategoryViewModel);

			switch (Result)
			{
				#region (Edit Sub Category Result)
				case CoreLayer.ViewModels.Category.SubCategory.EditSubCategoryResult.Error:
					ErrorAlert("ویرایش زیر دسته بندی با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Category.SubCategory.EditSubCategoryResult.Exist:
					ErrorAlert("نام زیر دسته بندی تکراری است!");
					break;
				case CoreLayer.ViewModels.Category.SubCategory.EditSubCategoryResult.Success:
					SuccessAlert("ویرایش دسته بندی با موفقیت انجام شد.");

					return RedirectToAction("IndexSubCategories", new { EditSubCategoryViewModel.CategoryId });
					#endregion
			}

			return View(EditSubCategoryViewModel);
		}
		#endregion
		#endregion

		#region (Remove)
		#region (Post)
		[HttpPost("Admin/SubCategories/Remove/{CategoryId}/{Id}")]
		public async Task<IActionResult> RemoveSubCategory(int CategoryId, int Id)
		{
			CoreLayer.ViewModels.Category.SubCategory.RemoveSubCategoryResult RemoveSubCategoryResult = await ICategoryService.RemoveSubCategoryAsync(Id);

			switch (RemoveSubCategoryResult)
			{
				#region (Remove Sub Category Result)
				case CoreLayer.ViewModels.Category.SubCategory.RemoveSubCategoryResult.SubCategoryNotFound:
					ErrorAlert("زیر دسته بندی یافت نشد!");
					break;
				case CoreLayer.ViewModels.Category.SubCategory.RemoveSubCategoryResult.Error:
					ErrorAlert("حذف زیر دسته بندی با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Category.SubCategory.RemoveSubCategoryResult.Success:
					SuccessAlert("حذف زیر دسته بندی با موفقیت انجام شد.");

					return RedirectToAction("DetailSubCategory", new { Id });
					#endregion
			}

			return RedirectToAction("IndexSubCategories", new { CategoryId });
		}
		#endregion
		#endregion

		#region (Delete)
		#region (Post)
		[HttpPost("Admin/SubCategories/Delete/{CategoryId}/{Id}")]
		public async Task<IActionResult> DeleteSubCategory(int CategoryId, int Id)
		{
			CoreLayer.ViewModels.Category.SubCategory.DeleteSubCategoryResult DeleteSubCategoryResult = await ICategoryService.DeleteSubCategoryAsync(Id);

			switch (DeleteSubCategoryResult)
			{
				#region (Delete Sub Category Result)
				case CoreLayer.ViewModels.Category.SubCategory.DeleteSubCategoryResult.SubCategoryNotFound:
					ErrorAlert("زیر دسته بندی یافت نشد!");
					break;
				case CoreLayer.ViewModels.Category.SubCategory.DeleteSubCategoryResult.Error:
					ErrorAlert("حذف زیر دسته بندی با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Category.SubCategory.DeleteSubCategoryResult.Success:
					SuccessAlert("حذف زیر دسته بندی با موفقیت انجام شد.");

					return RedirectToAction("IndexSubCategories", new { CategoryId });
					#endregion
			}

			return RedirectToAction("IndexSubCategories", new { CategoryId });
		}
		#endregion
		#endregion

		#region (Restore)
		#region (Post)
		[HttpPost("Admin/SubCategories/Restore/{CategoryId}/{Id}")]
		public async Task<IActionResult> RestoreSubCategory(int CategoryId, int Id)
		{
			CoreLayer.ViewModels.Category.SubCategory.RestoreSubCategoryResult RestoreSubCategoryResult = await ICategoryService.RestoreSubCategoryAsync(Id);

			switch (RestoreSubCategoryResult)
			{
				#region (Restore Sub Category Result)
				case CoreLayer.ViewModels.Category.SubCategory.RestoreSubCategoryResult.SubCategoryNotFound:
					ErrorAlert("زیر دسته بندی یافت نشد!");
					break;
				case CoreLayer.ViewModels.Category.SubCategory.RestoreSubCategoryResult.CategoryRemoved:
					ErrorAlert("امکان بازیابی زیر دسته بندی وجود ندارد");
					break;
				case CoreLayer.ViewModels.Category.SubCategory.RestoreSubCategoryResult.Error:
					ErrorAlert("حذف زیر دسته بندی با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Category.SubCategory.RestoreSubCategoryResult.Success:
					SuccessAlert("بازیابی زیر دسته بندی با موفقیت انجام شد.");

					return RedirectToAction("DetailSubCategory", new { Id });
					#endregion
			}

			return RedirectToAction("IndexSubCategories", new { CategoryId });
		}
		#endregion
		#endregion

		#region (Detail)
		#region (Get)
		[HttpGet("Admin/SubCategories/Detail/{Id}")]
		public async Task<IActionResult> DetailSubCategory(int Id)
		{
			DataLayer.Entities.Categories.SubCategory SubCategory = await ICategoryService.GetSubCategoryDetailAsync(Id);

			if (SubCategory == null)
			{
				return NotFound();
			}

			return View(SubCategory);
		}
		#endregion
		#endregion
		#endregion
	}
}
