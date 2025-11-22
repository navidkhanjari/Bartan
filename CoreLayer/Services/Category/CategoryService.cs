using CoreLayer.Utilities;
using CoreLayer.ViewModels.Category;
using CoreLayer.ViewModels.Post;
using DataLayer.Entities.Categories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CoreLayer.Services.Category
{
	public class CategoryService : ICategoryService
	{
		#region (Dependency Injection)
		private readonly DataLayer.Context.ApplicationContext Context;
		public CategoryService(DataLayer.Context.ApplicationContext Context)
		{
			this.Context = Context;
		}
		#endregion

		#region (Category)
		#region (Get Category)
		#region (By Id)
		#region (Async)
		public async Task<DataLayer.Entities.Categories.Category> GetCategoryByIdAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Categories.Category Category = await Context.Categories.Where(C => C.Id == Id).SingleOrDefaultAsync();

				if (Category == null)
				{
					return null;
				}

				return Category;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion

		#region (Sync)
		public DataLayer.Entities.Categories.Category GetCategoryByIdSync(int Id)
		{
			try
			{
				DataLayer.Entities.Categories.Category Category = Context.Categories.Where(C => C.Id == Id).SingleOrDefault();

				if (Category == null)
				{
					return null;
				}

				return Category;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion
		#endregion

		#region (By Name)
		public async Task<DataLayer.Entities.Categories.Category> GetCategoryByNameAsync(string Name)
		{
			try
			{
				DataLayer.Entities.Categories.Category Category = await Context.Categories.Where(C => C.Name == Name).SingleOrDefaultAsync();

				return Category;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion

		#region (Detail)
		public async Task<DataLayer.Entities.Categories.Category> GetCategoryDetailAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Categories.Category Category = await Context.Categories.Where(C => C.Id == Id).SingleOrDefaultAsync();

				if (Category == null)
				{
					return null;
				}

				return Category;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion
		#endregion

		#region (Get Categories)
		#region (Async)
		public async Task<List<DataLayer.Entities.Categories.Category>> GetCategoriesAsync()
		{
			try
			{
				List<DataLayer.Entities.Categories.Category> Categories = await Context.Categories.Include(C => C.SubCategories).OrderByDescending(C => C.CreatedDate).ToListAsync();

				if (Categories == null || Categories != null && Categories.Count == 0)
				{
					return null;
				}

				return Categories;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return null;
				#endregion
			}

		}
		#endregion



		#region (Sync)
		public List<DataLayer.Entities.Categories.Category> GetCategoriesSync()
		{
			try
			{
				List<DataLayer.Entities.Categories.Category> Categories = Context.Categories.Include(C => C.SubCategories).ToList();

				if (Categories == null || Categories != null && Categories.Count == 0)
				{
					return null;
				}

				return Categories;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return null;
				#endregion
			}

		}
        #endregion
        #endregion

      

        #region (Get Name)
        public string GetCategoryName(int CategoryId)
		{
			try
			{
				DataLayer.Entities.Categories.Category Category = Context.Categories.Where(C => C.Id == CategoryId).SingleOrDefault();

				return Category.Name;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion

		#region (Add Category)
		public async Task<AddCategoryResult> AddCategoryAsync(AddCategoryViewModel AddCategoryViewModel)
		{
			try
			{
				DataLayer.Entities.Categories.Category ExistCategory = await GetCategoryByNameAsync(AddCategoryViewModel.Name);

				if (ExistCategory != null)
				{
					return AddCategoryResult.Exist;
				}

				DataLayer.Entities.Categories.Category Category = new DataLayer.Entities.Categories.Category();

				Category.Name = AddCategoryViewModel.Name.Trim();
				Category.Slug = AddCategoryViewModel.Name.ToSlug();

				Category.MetaTitle = AddCategoryViewModel.MetaTitle.Trim();
				Category.MetaDescription = AddCategoryViewModel.MetaDescription.Trim();
				Category.MetaKeyWords = AddCategoryViewModel.MetaKeyWords.Trim();

                #region (Add Image To Server)
                Category.ImageName = Guid.NewGuid().ToString("N") + Path.GetExtension(AddCategoryViewModel.ImageName.FileName);

                AddCategoryViewModel.ImageName.AddImageToServer(Category.ImageName, FilePath.CategoryImageUploadPath, 250, 250, FilePath.CategoryImageThumbUploadPath);
                #endregion

                Category.CreatedBy = "ADMIN";
				Category.CreatedDate = DateTime.Now;

				Context.Categories.Add(Category);

				await Context.SaveChangesAsync();

				return AddCategoryResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return AddCategoryResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Edit Category)
		public async Task<EditCategoryResult> EditCategoryAsync(EditCategoryViewModel EditCategoryViewModel)
		{
			try
			{
				DataLayer.Entities.Categories.Category ExistCategory = await GetCategoryByNameAsync(EditCategoryViewModel.Name);

				if (ExistCategory != null && ExistCategory.Id != EditCategoryViewModel.CategoryId)
				{
					return EditCategoryResult.Exist;
				}

				DataLayer.Entities.Categories.Category Category = await GetCategoryByIdAsync(EditCategoryViewModel.CategoryId);

				Category.Name = EditCategoryViewModel.Name.Trim();
				Category.Slug = EditCategoryViewModel.Name.ToSlug();

                if (EditCategoryViewModel.NewImage != null)
                {
                    #region (Delete Old Image)
                    var ImagePath = Path.Combine(Directory.GetCurrentDirectory(), FilePath.CategoryImageUploadPath, Category.ImageName);
                    var ImageThumbPath = Path.Combine(Directory.GetCurrentDirectory(), FilePath.CategoryImageThumbUploadPath, Category.ImageName);

                    if (File.Exists(ImagePath) && File.Exists(ImageThumbPath))
                    {
                        File.Delete(ImageThumbPath);
                        File.Delete(ImagePath);
                    }
                    #endregion

                    Category.ImageName = Guid.NewGuid().ToString("N") + Path.GetExtension(EditCategoryViewModel.NewImage.FileName);

                    #region (Add New Image)
                    EditCategoryViewModel.NewImage.AddImageToServer(Category.ImageName, FilePath.CategoryImageUploadPath, 250, 250, FilePath.CategoryImageThumbUploadPath);
                    #endregion
                }

                Category.MetaTitle = EditCategoryViewModel.MetaTitle.Trim();
				Category.MetaDescription = EditCategoryViewModel.MetaDescription.Trim();
				Category.MetaKeyWords = EditCategoryViewModel.MetaKeyWords.Trim();

				Category.ModifiedBy = "ADMIN";
				Category.Modified = true;

				await Context.SaveChangesAsync();

				return EditCategoryResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return EditCategoryResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Remove Category)
		public async Task<RemoveCategoryResult> RemoveCategoryAsync(int Id)
		{
			DataLayer.Entities.Categories.Category Category = await GetCategoryByIdAsync(Id);

			if (Category == null)
			{
				#region (Category Is Null)
				return RemoveCategoryResult.CategoryNotFound;
				#endregion
			}

			try
			{
				bool HasSubCategory = await Context.SubCategories.AnyAsync(S => S.CategoryId == Category.Id && !S.Removed);

				if (HasSubCategory)
				{
					#region (Category Has Child)
					return RemoveCategoryResult.CanNotRemove;
					#endregion
				}

				Category.Removed = true;
				Category.RemovedBy = "ADMIN";

				await Context.SaveChangesAsync();

				return RemoveCategoryResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return RemoveCategoryResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Delete Category)
		public async Task<DeleteCategoryResult> DeleteCategoryAsync(int Id)
		{
			DataLayer.Entities.Categories.Category Category = await GetCategoryByIdAsync(Id);

			if (Category == null)
			{
				#region (Category Is Null)
				return DeleteCategoryResult.CategoryNotFound;
				#endregion
			}

			try
			{
				bool HasSubCategory = await Context.SubCategories.AnyAsync(S => S.CategoryId == Category.Id);

				if (HasSubCategory)
				{
					#region (Category Has Child)
					return DeleteCategoryResult.CanNotRemove;
					#endregion
				}

				Context.Categories.Remove(Category);

				await Context.SaveChangesAsync();

				return DeleteCategoryResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return DeleteCategoryResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Restore Category)
		public async Task<RestoreCategoryResult> RestoreCategoryAsync(int Id)
		{
			DataLayer.Entities.Categories.Category Category = await GetCategoryByIdAsync(Id);

			if (Category == null)
			{
				#region (Category Is Null)
				return RestoreCategoryResult.CategoryNotFound;
				#endregion
			}

			try
			{
				Category.Removed = false;
				Category.RemovedBy = "ADMIN";

				await Context.SaveChangesAsync();

				return RestoreCategoryResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return RestoreCategoryResult.Error;
				#endregion
			}
		}
		#endregion
		#endregion

		#region (Sub Category)
		#region (Get Sub Category)
		#region (By Id)
		#region (Async)
		public async Task<DataLayer.Entities.Categories.SubCategory> GetSubCategoryByIdAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Categories.SubCategory SubCategory = await Context.SubCategories.Where(S => S.Id == Id).SingleOrDefaultAsync();

				if (SubCategory == null)
				{
					return null;
				}

				return SubCategory;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion

		#region (Sync)
		public DataLayer.Entities.Categories.SubCategory GetSubCategoryByIdSync(int Id)
		{
			try
			{
				DataLayer.Entities.Categories.SubCategory SubCategory = Context.SubCategories.Where(S => S.Id == Id).SingleOrDefault();

				if (SubCategory == null)
				{
					return null;
				}

				return SubCategory;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion

		#region (Detail)
		public async Task<DataLayer.Entities.Categories.SubCategory> GetSubCategoryDetailAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Categories.SubCategory SubCategory = await Context.SubCategories.Where(S => S.Id == Id).SingleOrDefaultAsync();

				if (SubCategory == null)
				{
					return null;
				}

				return SubCategory;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion
		#endregion

		#region (By Name)
		public async Task<DataLayer.Entities.Categories.SubCategory> GetSubCategoryByNameAsync(int CategoryId, string Name)
		{
			try
			{
				DataLayer.Entities.Categories.SubCategory SubCategory = await Context.SubCategories.Where(S => S.Name == Name && S.CategoryId == CategoryId).SingleOrDefaultAsync();

				return SubCategory;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion
		#endregion

		#region (Get Sub Categories)
		#region (Async)
		public async Task<List<DataLayer.Entities.Categories.SubCategory>> GetSubCategoriesAsync(int CategoryId)
		{
			try
			{
				List<DataLayer.Entities.Categories.SubCategory> SubCategories = await Context.SubCategories.Include(P => P.Products).Where(S => S.CategoryId == CategoryId).ToListAsync();

				if (SubCategories == null)
				{
					return null;
				}

				return SubCategories;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion

		#region (Sync)
		public List<DataLayer.Entities.Categories.SubCategory> GetSubCategorieSync(int CategoryId)
		{
			try
			{
				List<DataLayer.Entities.Categories.SubCategory> SubCategories = Context.SubCategories.Where(S => S.CategoryId == CategoryId).ToList();

				if (SubCategories == null)
				{
					return null;
				}

				return SubCategories;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion
		#endregion

		#region (Add Sub Category)
		public async Task<ViewModels.Category.SubCategory.AddSubCategoryResult> AddSubCategoryAsync(ViewModels.Category.SubCategory.AddSubCategoryViewModel AddSubCategoryViewModel)
		{
			try
			{
				DataLayer.Entities.Categories.SubCategory ExistSubCategory = await GetSubCategoryByNameAsync(AddSubCategoryViewModel.CategoryId, AddSubCategoryViewModel.Name);

				if (ExistSubCategory != null && AddSubCategoryViewModel.CategoryId == ExistSubCategory.CategoryId)
				{
					return ViewModels.Category.SubCategory.AddSubCategoryResult.Exist;
				}

				DataLayer.Entities.Categories.SubCategory SubCategory = new DataLayer.Entities.Categories.SubCategory();

				SubCategory.Name = AddSubCategoryViewModel.Name;
				SubCategory.Slug = AddSubCategoryViewModel.Name.ToSlug();
				SubCategory.CategoryId = AddSubCategoryViewModel.CategoryId;

				SubCategory.MetaTitle = AddSubCategoryViewModel.MetaTitle;
				SubCategory.MetaDescription = AddSubCategoryViewModel.MetaDescription;
				SubCategory.MetaKeyWords = AddSubCategoryViewModel.MetaKeyWords;

				SubCategory.CreatedBy = "ADMIN";
				SubCategory.CreatedDate = DateTime.Now;

				Context.SubCategories.Add(SubCategory);

				await Context.SaveChangesAsync();

				return ViewModels.Category.SubCategory.AddSubCategoryResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return ViewModels.Category.SubCategory.AddSubCategoryResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Edit Sub Category)
		public async Task<ViewModels.Category.SubCategory.EditSubCategoryResult> EditSubCategoryAsync(ViewModels.Category.SubCategory.EditSubCategoryViewModel EditSubCategoryViewModel)
		{
			try
			{
				DataLayer.Entities.Categories.SubCategory ExistSubCategory = await GetSubCategoryByNameAsync(EditSubCategoryViewModel.CategoryId, EditSubCategoryViewModel.Name);

				if (ExistSubCategory != null && ExistSubCategory.Id != EditSubCategoryViewModel.SubCategoryId && ExistSubCategory.CategoryId == EditSubCategoryViewModel.CategoryId)
				{
					return ViewModels.Category.SubCategory.EditSubCategoryResult.Exist;
				}

				DataLayer.Entities.Categories.SubCategory SubCategory = await GetSubCategoryByIdAsync(EditSubCategoryViewModel.SubCategoryId);

				SubCategory.Name = EditSubCategoryViewModel.Name;
				SubCategory.Slug = EditSubCategoryViewModel.Name.ToSlug();

				SubCategory.MetaTitle = EditSubCategoryViewModel.MetaTitle;
				SubCategory.MetaDescription = EditSubCategoryViewModel.MetaDescription;
				SubCategory.MetaKeyWords = EditSubCategoryViewModel.MetaKeyWords;

				SubCategory.ModifiedBy = "ADMIN";
				SubCategory.Modified = true;

				await Context.SaveChangesAsync();

				return ViewModels.Category.SubCategory.EditSubCategoryResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return ViewModels.Category.SubCategory.EditSubCategoryResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Remove Sub Category)
		public async Task<ViewModels.Category.SubCategory.RemoveSubCategoryResult> RemoveSubCategoryAsync(int Id)
		{
			DataLayer.Entities.Categories.SubCategory SubCategory = await GetSubCategoryByIdAsync(Id);

			if (SubCategory == null)
			{
				#region (Sub Category Is Null)
				return ViewModels.Category.SubCategory.RemoveSubCategoryResult.SubCategoryNotFound;
				#endregion
			}

			bool Existproduct = await Context.Products.AnyAsync(P => P.SubCategoryId == SubCategory.Id && !P.Removed);

			if (Existproduct)
			{
				#region (Products Not Removed)
				return ViewModels.Category.SubCategory.RemoveSubCategoryResult.Error;
				#endregion
			}

			try
			{
				SubCategory.Removed = true;
				SubCategory.RemovedBy = "ADMIN";

				await Context.SaveChangesAsync();

				return ViewModels.Category.SubCategory.RemoveSubCategoryResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return ViewModels.Category.SubCategory.RemoveSubCategoryResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Delete Sub Category)
		public async Task<ViewModels.Category.SubCategory.DeleteSubCategoryResult> DeleteSubCategoryAsync(int Id)
		{
			DataLayer.Entities.Categories.SubCategory SubCategory = await GetSubCategoryByIdAsync(Id);

			if (SubCategory == null)
			{
				#region (Sub Category Is Null)
				return ViewModels.Category.SubCategory.DeleteSubCategoryResult.SubCategoryNotFound;
				#endregion
			}

			if (SubCategory.Products != null && SubCategory.Products.Count > 0)
			{
				#region (Products Exist)
				return ViewModels.Category.SubCategory.DeleteSubCategoryResult.Error;
				#endregion
			}

			try
			{
				Context.Remove(SubCategory);

				await Context.SaveChangesAsync();

				return ViewModels.Category.SubCategory.DeleteSubCategoryResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return ViewModels.Category.SubCategory.DeleteSubCategoryResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Restore Sub Category)
		public async Task<ViewModels.Category.SubCategory.RestoreSubCategoryResult> RestoreSubCategoryAsync(int Id)
		{
			DataLayer.Entities.Categories.SubCategory SubCategory = await GetSubCategoryByIdAsync(Id);

			if (SubCategory == null)
			{
				#region (Sub Category Is Null)
				return ViewModels.Category.SubCategory.RestoreSubCategoryResult.SubCategoryNotFound;
				#endregion
			}

			try
			{
				bool HasRemovedCategory = await Context.Categories.AnyAsync(C => C.Id == SubCategory.CategoryId && C.Removed);

				if (HasRemovedCategory)
				{
					#region (Category Removed)
					return ViewModels.Category.SubCategory.RestoreSubCategoryResult.CategoryRemoved;
					#endregion
				}

				SubCategory.Removed = false;
				SubCategory.RemovedBy = "ADMIN";

				await Context.SaveChangesAsync();

				return ViewModels.Category.SubCategory.RestoreSubCategoryResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return ViewModels.Category.SubCategory.RestoreSubCategoryResult.Error;
				#endregion
			}
		}

        #endregion
        #endregion
    }
}
