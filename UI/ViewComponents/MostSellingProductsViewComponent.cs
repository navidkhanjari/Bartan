using CoreLayer.Services.Product;
using Microsoft.AspNetCore.Mvc;

namespace UI.ViewComponents
{
    public class MostSellingProductsViewComponent : ViewComponent
    {
        #region (Dependency Injection)
        private readonly IProductService _productService;

        public MostSellingProductsViewComponent(IProductService productService)
        {
            _productService = productService;
        }
        #endregion

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = await _productService.GetMostSellingProductsForShowAsync(12);

            return View("MostSellingProducts", model);
        }
    }
}
