using CoreLayer.ViewModels.Category;
using CoreLayer.ViewModels.Category.SubCategory;
using System.Collections.Generic;

namespace CoreLayer.Mappers.Categories
{
    public class CategoryMapper
    {
        #region (Category Map To Edit Category ViewModel)
        public static EditCategoryViewModel CategoryMapToEditCategoryViewModel(DataLayer.Entities.Categories.Category Category)
        {
            return new EditCategoryViewModel()
            {
                CategoryId = Category.Id,
                Name = Category.Name,
                ImageName = Category.ImageName,
                MetaDescription = Category.MetaDescription,
                MetaTitle = Category.MetaTitle,
                MetaKeyWords = Category.MetaKeyWords,
            };
        }
        #endregion

        #region (Sub Category Map To Edit Sub Category ViewModel)
        public static EditSubCategoryViewModel SubCategoryMapToEditSubCategoryViewModel(DataLayer.Entities.Categories.SubCategory SubCategory)
        {
            return new EditSubCategoryViewModel()
            {
                SubCategoryId = SubCategory.Id,
                CategoryId = SubCategory.CategoryId,
                Name = SubCategory.Name,
                MetaDescription = SubCategory.MetaDescription,
                MetaTitle = SubCategory.MetaTitle,
                MetaKeyWords = SubCategory.MetaKeyWords,
            };
        }
        #endregion

        #region(Category Map To Categories For Show ViewModel)
        public static List<CategoriesForShow> CategoryMapToCategoriesForShowViewModel(List<DataLayer.Entities.Categories.Category> Categories)
        {
            if (Categories == null || Categories != null && Categories.Count < 0)
            {
                return null;
            }

            List<CategoriesForShow> CategoriesForShow = new List<CategoriesForShow>();

            for (int Index = 0; Index < Categories.Count; Index++)
            {
                CategoriesForShow CategoryForShow = new CategoriesForShow()
                {
                    Id = Categories[Index].Id,
                    Name = Categories[Index].Name,
                    ImageName = Categories[Index].ImageName,
                };

                CategoriesForShow.Add(CategoryForShow);
            }

            return CategoriesForShow;
        }
        #endregion
    }
}
