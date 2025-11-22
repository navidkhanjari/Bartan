using CoreLayer.Services.Category;
using Microsoft.AspNetCore.Mvc;

namespace UI.ViewComponents
{
    public class MainCategoriesViewComponent : ViewComponent
    {
        #region (Dependency Injection)
        private readonly ICategoryService _categoryService;

        public MainCategoriesViewComponent(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        #endregion

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = await _categoryService.GetCategoriesAsync();

            return View("MainCategories", model);
        }
    }
}
