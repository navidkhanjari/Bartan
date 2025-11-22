using CoreLayer.Services.Product;
using Microsoft.AspNetCore.Mvc;

namespace UI.ViewComponents
{
    public class MostVisitedProductsViewComponent : ViewComponent
    {
        #region (Dependency Injection)
        private readonly IProductService _productService;

        public MostVisitedProductsViewComponent(IProductService productService)
        {
            _productService = productService;
        }
        #endregion

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = await _productService.GetRandomProductsForShowAsync(12);

            return View("MostVisitedProducts", model);
        }
    }
}
