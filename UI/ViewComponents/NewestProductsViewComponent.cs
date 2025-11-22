using CoreLayer.Services.Product;
using Microsoft.AspNetCore.Mvc;

namespace UI.ViewComponents
{
    public class NewestProductsViewComponent : ViewComponent
    {
        #region (Dependency Injection)
        private readonly IProductService  _productService;

        public NewestProductsViewComponent(IProductService productService)
        {
            _productService = productService;
        }
        #endregion

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = await _productService.GetRecentProductsForShowAsync(12);

            return View("NewestProducts", model);
        }
    }

    
}
