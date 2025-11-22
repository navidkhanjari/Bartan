using CoreLayer.ViewModels.Category;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CoreLayer.Services.Category
{
	public interface ICategoryService
	{
		Task<List<DataLayer.Entities.Categories.Category>> GetCategoriesAsync();
        List<DataLayer.Entities.Categories.Category> GetCategoriesSync();
		Task<List<DataLayer.Entities.Categories.SubCategory>> GetSubCategoriesAsync(int CategoryId);
		List<DataLayer.Entities.Categories.SubCategory> GetSubCategorieSync(int CategoryId);

		Task<DataLayer.Entities.Categories.Category> GetCategoryByIdAsync(int Id);
		DataLayer.Entities.Categories.Category GetCategoryByIdSync(int Id);
		Task<DataLayer.Entities.Categories.Category> GetCategoryByNameAsync(string Name);
		Task<DataLayer.Entities.Categories.Category> GetCategoryDetailAsync(int Id);

		string GetCategoryName(int CategoryId);

		Task<DataLayer.Entities.Categories.SubCategory> GetSubCategoryByIdAsync(int Id);
		DataLayer.Entities.Categories.SubCategory GetSubCategoryByIdSync(int Id);
		Task<DataLayer.Entities.Categories.SubCategory> GetSubCategoryByNameAsync(int CategoryId, string Name);
		Task<DataLayer.Entities.Categories.SubCategory> GetSubCategoryDetailAsync(int Id);

		Task<AddCategoryResult> AddCategoryAsync(AddCategoryViewModel AddCategoryViewModel);
		Task<EditCategoryResult> EditCategoryAsync(EditCategoryViewModel EditCategoryViewModel);
		Task<RemoveCategoryResult> RemoveCategoryAsync(int Id);
		Task<DeleteCategoryResult> DeleteCategoryAsync(int Id);
		Task<RestoreCategoryResult> RestoreCategoryAsync(int Id);

		Task<ViewModels.Category.SubCategory.AddSubCategoryResult> AddSubCategoryAsync(ViewModels.Category.SubCategory.AddSubCategoryViewModel AddSubCategoryViewModel);
		Task<ViewModels.Category.SubCategory.EditSubCategoryResult> EditSubCategoryAsync(ViewModels.Category.SubCategory.EditSubCategoryViewModel EditSubCategoryViewModel);
		Task<ViewModels.Category.SubCategory.RemoveSubCategoryResult> RemoveSubCategoryAsync(int Id);
		Task<ViewModels.Category.SubCategory.DeleteSubCategoryResult> DeleteSubCategoryAsync(int Id);
		Task<ViewModels.Category.SubCategory.RestoreSubCategoryResult> RestoreSubCategoryAsync(int Id);
	}
}
